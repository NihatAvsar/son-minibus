using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Media;
using System.Diagnostics;
using Hat07;
public class Preview : Form,IStage {
    Bitmap atlas;
    Graphics g;
    Shift game;
    bool test;
    string saved="";
    string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Hat07","demo.txt");
    HashSet<Keys> down=new HashSet<Keys>();
    Dictionary<int,Font> fonts=new Dictionary<int,Font>();
    Dictionary<uint,Brush> paints=new Dictionary<uint,Brush>();
    SoundPlayer[] fx=new SoundPlayer[4];
    Timer clock=new Timer();
    Stopwatch elapsed=Stopwatch.StartNew();
    StringFormat left=new StringFormat(),mid=new StringFormat();
    static string Key(Keys k){return k>=Keys.D1&&k<=Keys.D5?((int)(k-Keys.D0)).ToString():k==Keys.Enter?"return":k.ToString().ToLowerInvariant();}
    public Preview(bool testing){
        test=testing;DoubleBuffered=true;Text="Son Minibüs    /    Hat 07    ·    Windows önizlemesi";
        BackColor=Color.Black;StartPosition=FormStartPosition.CenterScreen;
        int w=Math.Min(1280,Screen.PrimaryScreen.WorkingArea.Width-80);ClientSize=new Size(w,w*9/16);
        MinimumSize=new Size(700,470);
        atlas=new Bitmap(typeof(Preview).Assembly.GetManifestResourceStream("atlas"));
        left.LineAlignment=mid.LineAlignment=mid.Alignment=StringAlignment.Center;
        for(int j=0;j<4;j++){
            float[] wave=Tone.Make(j);var stream=new MemoryStream();var bw=new BinaryWriter(stream);
            bw.Write(0x46464952);bw.Write(36+wave.Length*2);bw.Write(0x45564157);bw.Write(0x20746d66);bw.Write(16);bw.Write(65537);bw.Write(22050);bw.Write(44100);bw.Write(1048578);bw.Write(0x61746164);bw.Write(wave.Length*2);
            foreach(float v in wave)bw.Write((short)(v*32760));
            stream.Position=0;fx[j]=new SoundPlayer(stream);
        }
        game=new Shift(this);
        KeyDown+=(s,e)=>{if(down.Add(e.KeyCode))game.Key(Key(e.KeyCode));};
        KeyUp+=(s,e)=>down.Remove(e.KeyCode);
        Deactivate+=(s,e)=>down.Clear();
        MouseDown+=(s,e)=>Pointer(e,true);MouseMove+=(s,e)=>Pointer(e,false);
        clock.Interval=16;clock.Tick+=(s,e)=>{
            float dt=(float)elapsed.Elapsed.TotalSeconds;elapsed.Restart();
            if(!Focused)return;
            game.Tick(dt,Held(Keys.D,Keys.Right)-Held(Keys.A,Keys.Left),Held(Keys.S,Keys.Down)-Held(Keys.W,Keys.Up),down.Contains(Keys.Space));Invalidate();
        };
        if(!test)clock.Start();
    }
    float ScaleFactor {get{return Math.Min(ClientSize.Width/1280f,ClientSize.Height/720f);}}
    void Pointer(MouseEventArgs e,bool click){game.Click((int)((e.X-ClientSize.Width*.5f)/ScaleFactor+640),(int)((e.Y-ClientSize.Height*.5f)/ScaleFactor+360),click);}
    int Held(Keys a,Keys b){return down.Contains(a)||down.Contains(b)?1:0;}
    protected override void OnPaint(PaintEventArgs e){
        base.OnPaint(e);if(game==null)return;g=e.Graphics;
        float s=ScaleFactor;g.TranslateTransform((ClientSize.Width-1280*s)/2,(ClientSize.Height-720*s)/2);g.ScaleTransform(s,s);g.SetClip(new Rectangle(0,0,1280,720));Render();
    }
    void Render(){
        g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;game.Draw();
    }
    Brush PaintFor(uint rgba){
        if(!paints.ContainsKey(rgba))paints[rgba]=new SolidBrush(Color.FromArgb((int)(rgba>>8|rgba<<24)));
        return paints[rgba];
    }
    Font FontFor(int px){
        if(!fonts.ContainsKey(px))fonts[px]=new Font("Segoe UI",px,FontStyle.Bold,GraphicsUnit.Pixel);
        return fonts[px];
    }
    public void Sprite(int u,int v,int w,int h,int x,int y,int width,int height){
        g.DrawImage(atlas,new Rectangle(x,y,width,height),u,v,w,h,GraphicsUnit.Pixel);
    }
    public void Fill(int x,int y,int w,int h,uint rgba){g.FillRectangle(PaintFor(rgba),x,y,w,h);}
    public void Write(string v,int x,int y,int w,int h,int px,uint col,bool center){
        while(px>15&&g.MeasureString(v,FontFor(px),w).Height>h)px--;
        g.DrawString(v,FontFor(px),PaintFor(col),new RectangleF(x,y,w,h),center?mid:left);
    }
    public void Sound(int id){if(!test)try{fx[id].Play();}catch(InvalidOperationException){}}
    public string Read(){if(test)return saved;return File.Exists(path)?File.ReadAllText(path):"";}
    public void Save(string data){if(test){saved=data;return;}Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,data);}
    [STAThread] public static void Main(){
        Application.EnableVisualStyles();
        Application.Run(new Preview(false));
    }
}
