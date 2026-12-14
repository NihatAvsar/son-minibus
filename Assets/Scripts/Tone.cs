using System;
namespace Hat07 {
public static class Tone {
    public static float[] Make(int id){
        float[] a=new float[new[]{1500,10800,16200,20000}[id]];
        Random rng=new Random(7);
        for(int j=0;j<a.Length;j++){
            double t=j/22050.0,noise=rng.NextDouble()*2-1;
            double u=t%.30;
            double wave=id==0?Math.Sin(t*2900)*Math.Exp(-65*t):
                id==1?(.7*Math.Sin(t*(360-t*210))+.3*noise)*Math.Exp(-4*t):
                id==2?(.6*noise+.4*Math.Sin(4500*t))*Math.Sin(t*14)*Math.Exp(-2*t):
                (Math.Sin(u*9120)+.5*Math.Sin(u*20500))*Math.Exp(-22*u);
            a[j]=(float)wave*.23f;
        }
        return a;
    }
}
}
