using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BeOCD
{
    // The same top-left 1280 x 720 coordinate system is used for drawing and picking.
    public sealed class RoomCanvas
    {
        public readonly RectTransform root;
        readonly List<RawImage> images=new List<RawImage>();
        readonly List<Text> texts=new List<Text>();
        readonly Font font;
        int imageCount,textCount,order;
        public RoomCanvas(Transform parent,Camera camera)
        {
            var canvas=new GameObject("Bathroom • 1280 × 720",typeof(RectTransform),typeof(Canvas)).GetComponent<Canvas>();
            canvas.renderMode=RenderMode.WorldSpace;
            canvas.worldCamera=camera;
            root=(RectTransform)canvas.transform;
            root.SetParent(parent,false);
            root.sizeDelta=new Vector2(1280,720);
            root.localScale=Vector3.one/128f;
            font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        T Take<T>(List<T> pool,int index,Rect r) where T:Graphic
        {
            if(index==pool.Count)
            {
                var go=new GameObject(typeof(T).Name,typeof(RectTransform),typeof(CanvasRenderer));
                var item=go.AddComponent<T>();
                item.raycastTarget=false;
                var t=item.rectTransform;
                t.SetParent(root,false);
                t.pivot=t.anchorMin=t.anchorMax=new Vector2(0,1);
                pool.Add(item);
            }
            var view=pool[index];
            if(!view.enabled)view.enabled=true;
            var rect=view.rectTransform;
            if(rect.GetSiblingIndex()!=order)rect.SetSiblingIndex(order);
            order++;
            rect.sizeDelta=r.size;
            rect.anchoredPosition=new Vector2(r.x,-r.y);
            return view;
        }
        public void Begin(){imageCount=textCount=order=0;}
        public void End()
        {
            for(int i=imageCount;i<images.Count;i++)images[i].enabled=false;
            for(int i=textCount;i<texts.Count;i++)texts[i].enabled=false;
        }
        static Color32 ColorOf(int rgb,float alpha=1f)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,(byte)Mathf.Clamp(Mathf.RoundToInt(alpha*255f),0,255));

        public void Image(Rect r,Sprite sprite,Color? color=null)
        {
            if(!sprite)
            {
                Tile(r,Texture2D.whiteTexture,new Rect(0,0,1,1),color??Color.white);
                return;
            }
            var t=sprite.texture;
            var s=sprite.rect;
            var uv=new Rect(s.x/t.width,s.y/t.height,s.width/t.width,s.height/t.height);
            Tile(r,t,uv,color??Color.white);
        }
        public void Tile(Rect r,Texture texture,Rect uv,Color tint)
        {
            var image=Take(images,imageCount++,r);
            image.texture=texture;
            image.uvRect=uv;
            image.color=tint;
        }
        public void Fill(Rect r,int rgb,float alpha=1f)=>Image(r,null,ColorOf(rgb,alpha));
        public void Card(Rect r,int color,int border,float alpha=1f)
        {
            Fill(r,border,alpha);
            Fill(new Rect(r.x+2,r.y+2,r.width-4,r.height-4),color,alpha);
        }
        public void Label(Rect r,string value,int size=15,int color=0xfff1dd, bool paragraph=false, bool fit=false, float alpha=1f)
        {
            var text=Take(texts,textCount++,r);
            text.font=font;
            text.fontSize=size;
            text.alignment=paragraph?TextAnchor.MiddleLeft:TextAnchor.MiddleCenter;
            text.fontStyle=FontStyle.Bold;
            text.horizontalOverflow=paragraph||fit?HorizontalWrapMode.Wrap:HorizontalWrapMode.Overflow;
            text.verticalOverflow=fit?VerticalWrapMode.Truncate:VerticalWrapMode.Overflow;
            text.resizeTextForBestFit=fit;
            text.resizeTextMinSize=9;
            text.resizeTextMaxSize=size;
            text.color=ColorOf(color,alpha);
            text.text=value;
        }
    }
}
