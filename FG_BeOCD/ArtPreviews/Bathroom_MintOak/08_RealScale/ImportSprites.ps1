# Rebuild only the native V3 room sprites. Run with PowerShell 7 on Windows.
$ErrorActionPreference='Stop'
$art=(Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$game=(Resolve-Path "$art/../../Assets/_Game/Demos").Path
$room="$game/BathroomV3"
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies 'System.Console','System.Drawing.Common','System.Drawing.Primitives','System.Private.Windows.Core','System.Private.Windows.GdiPlus' -TypeDefinition @'
using System;
using System.Drawing;
public class Sheet {
 public static Bitmap Slice(Bitmap src, int n,int w,int h) {
   int[] xs={40,275,502,745,965,1230},ys={25,281,510,744,990,1210};
   int l=src.Width,r=0,t=src.Height,b=0;
   int index=n-41;
   if(n<=40) {
     xs=new[]{0,362,724,1086,1448};ys=new[]{0,362,724,1086};
     index=n>30?n-31:(n-1)%12;
   }
   if(n==27){xs=new[]{0,src.Width};ys=new[]{0,src.Height};index=0;}
   int row=index/(xs.Length-1),col=index%(xs.Length-1);
   for(int y=ys[row];y<ys[row+1];y++)for(int x=xs[col];x<xs[col+1];x++){
     if(src.GetPixel(x,y).A<200)continue;
     l=Math.Min(l,x);r=Math.Max(r,x);t=Math.Min(t,y);b=Math.Max(b,y);
   }
   Console.WriteLine("{0} | {1},{2}..{3},{4}",index,l,t,r,b);
   Bitmap dest=new Bitmap(w+4,h+4);
   for(int y=0;y<h;y++)for(int x=0;x<w;x++){
     int R=0,G=0,B=0,A=0;
     for(int yy=0;yy<6;yy++)for(int xx=0;xx<6;xx++){
       Color c=src.GetPixel(l+(12*x+xx*2+1)*(r-l+1)/(12*w),t+(12*y+yy*2+1)*(b-t+1)/(12*h));
       if(c.A<158)continue; R+=c.R*c.A;G+=c.G*c.A;B+=c.B*c.A;A+=c.A;
     }
     if(A<36*118)continue;
     dest.SetPixel(x+2,y+2,Color.FromArgb(R/A,G/A,B/A));
   }
   return dest;
 }

}
'@
$spec=(Get-Content "$room/RoomSetup.json" -Raw|ConvertFrom-Json).roomScale
$items=(Get-Content "$game/BathroomV2/Manifest.json" -Raw|ConvertFrom-Json).items
$sheet=@{
 bath=[Drawing.Bitmap]::new("$art/02_Assets/Source/Bath.png")
 wash=[Drawing.Bitmap]::new("$art/02_Assets/Source/Laundry.png")
 bin=[Drawing.Bitmap]::new("$game/BathroomV2/Sprites/Room/BTH_27_Bin.png")
 extra=[Drawing.Bitmap]::new("$art/04_V2/Source/Extras.png")
 small=[Drawing.Bitmap]::new("$art/06_Isometric25/Source/Isometric25.png")
}
try{
 foreach($key in $spec.PSObject.Properties.Name){
   $n=[int]$key.Substring(4)
   $src=if($n -le 12){'bath'}elseif($n -le 24){'wash'}elseif($n -eq 27){'bin'}elseif($n -in 39,40){'extra'}elseif($n -ge 41){'small'}else{throw "No source cell for $key"}
   $item=$items|Where-Object id -eq $key
   $w,$h=$spec.$key.artSizePx
   $img=[Sheet]::Slice($sheet[$src],$n,$w,$h)
   $img.Save("$room/$($item.file)",[Drawing.Imaging.ImageFormat]::Png)
   $img.Dispose()
 }
}finally{foreach($s in $sheet.Values){$s.Dispose()}}
