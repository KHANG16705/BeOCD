using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BeOCD.BathV2
{
    // The same top-left 1280 x 720 coordinate system is used for drawing and picking.
    public sealed class BathCanvas
    {
        public readonly RectTransform root;
        readonly List<RawImage> images=new List<RawImage>();
        readonly List<Text> texts=new List<Text>();
        readonly Font font;
        int imageCount,textCount,order;
        public BathCanvas(Transform parent,Camera camera)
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
        static Color32 ColorOf(int rgb) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);

        public void Image(Rect r,Sprite sprite,Color? color=null)
        {
            var image=Take(images,imageCount++,r);
            image.texture=sprite?sprite.texture:Texture2D.whiteTexture;
            image.color=color??Color.white;
        }
        public void Fill(Rect r,int rgb)=>Image(r,null,ColorOf(rgb));
        public void Card(Rect r,int color,int border)
        {
            Fill(r,border);
            Fill(new Rect(r.x+2,r.y+2,r.width-4,r.height-4),color);
        }
        public void Label(Rect r,string value,int size=15,int color=0xfff1dd)
        {
            var text=Take(texts,textCount++,r);
            text.font=font;
            text.fontSize=size;
            text.alignment=TextAnchor.MiddleCenter;
            text.fontStyle=FontStyle.Bold;
            text.horizontalOverflow=HorizontalWrapMode.Overflow;
            text.verticalOverflow=VerticalWrapMode.Overflow;
            text.color=ColorOf(color);
            text.text=value;
        }
    }
}
