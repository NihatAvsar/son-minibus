using UnityEngine;
using Hat07;
using System;

public sealed class NightBus : MonoBehaviour,IStage,ISettingsStage {
    Texture2D atlas;
    Shift shift;
    GUIStyle text;
    AudioSource speaker;
    AudioClip[] sounds = new AudioClip[4];
    Vector2 pointer;
    void Awake(){
        Application.targetFrameRate=60;
        var camera=gameObject.AddComponent<Camera>();
        camera.clearFlags=CameraClearFlags.SolidColor;
        camera.backgroundColor=Color.black;
        camera.cullingMask=0;
        gameObject.AddComponent<AudioListener>();
        speaker=gameObject.AddComponent<AudioSource>();
        for(int i=0;i<4;i++){
            float[] wave=Tone.Make(i);
            sounds[i]=AudioClip.Create("Hat07 "+i,wave.Length,1,22050,false);
            sounds[i].SetData(wave,0);
        }
        atlas=new Texture2D(2,2,TextureFormat.RGBA32,false);
        atlas.LoadImage(Resources.Load<TextAsset>("Atlas").bytes);
        atlas.filterMode=FilterMode.Point;
        shift=new Shift(this);
    }
    static int Axis(KeyCode n,KeyCode m,KeyCode p,KeyCode q){
        return ((Input.GetKey(p)||Input.GetKey(q))?1:0)-((Input.GetKey(n)||Input.GetKey(m))?1:0);
    }
    readonly KeyCode[] keys={KeyCode.Escape,KeyCode.E,KeyCode.F,KeyCode.R,KeyCode.N,KeyCode.W,KeyCode.S,KeyCode.UpArrow,KeyCode.DownArrow,KeyCode.Space,KeyCode.Return,KeyCode.Alpha1,KeyCode.Alpha2,KeyCode.Alpha3,KeyCode.Alpha4,KeyCode.Alpha5,KeyCode.LeftArrow,KeyCode.RightArrow,KeyCode.A,KeyCode.D,KeyCode.M};
    readonly string[] names={"escape","e","f","r","n","w","s","up","down","space","return","1","2","3","4","5","left","right","a","d","m"};
    void Update(){
        for(int k=0;k<keys.Length;k++)if(Input.GetKeyDown(keys[k])){shift.Key(names[k]);break;}
        float s=Mathf.Min(Screen.width/1280f,Screen.height/720f);
        Vector2 p=new Vector2((Input.mousePosition.x-Screen.width*.5f)/s+640,(Screen.height*.5f-Input.mousePosition.y)/s+360);
        bool click=Input.GetMouseButtonDown(0);
        if(click||p!=pointer)shift.Click((int)p.x,(int)p.y,click);
        pointer=p;
        shift.Tick(Time.deltaTime,Axis(KeyCode.A,KeyCode.LeftArrow,KeyCode.D,KeyCode.RightArrow),Axis(KeyCode.W,KeyCode.UpArrow,KeyCode.S,KeyCode.DownArrow),Input.GetKey(KeyCode.Space));
    }
    void OnGUI(){
        if(Event.current.type!=EventType.Repaint)return;
        if(text==null)text=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold,wordWrap=true,clipping=TextClipping.Clip};
        float s=Mathf.Min(Screen.width/1280f,Screen.height/720f);
        var old=GUI.matrix;
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*s)*.5f,(Screen.height-720*s)*.5f,0),Quaternion.identity,new Vector3(s,s,1));
        GUI.BeginGroup(new Rect(0,0,1280,720));shift.Draw();GUI.EndGroup();
        GUI.matrix=old;
    }
    public void Sprite(int u,int v,int w,int h,int x,int y,int width,int height){
        GUI.DrawTextureWithTexCoords(new Rect(x,y,width,height),atlas,new Rect(u/1280f,1-(v+h)/2520f,w/1280f,h/2520f));
    }
    static Color32 Col(uint c){return new Color32((byte)(c>>24),(byte)(c>>16),(byte)(c>>8),(byte)c);}
    public void Fill(int x,int y,int w,int h,uint rgba){
        GUI.color=Col(rgba);GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    public void Write(string value,int x,int y,int w,int h,int px,uint color,bool center){
        text.normal.textColor=Col(color);text.fontSize=px;
        text.alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        var content=new GUIContent(value);
        while(text.fontSize>15&&text.CalcHeight(content,w)>h)text.fontSize--;
        GUI.Label(new Rect(x,y,w,h),content,text);
    }
    public string Read(){return PlayerPrefs.GetString("hat07-v1","");}
    public void Save(string data){PlayerPrefs.SetString("hat07-v1",data);PlayerPrefs.Save();}
    public int ReadSettings(){return PlayerPrefs.GetInt("hat07-settings-v1",1);}
    public void SaveSettings(int flags){PlayerPrefs.SetInt("hat07-settings-v1",flags);PlayerPrefs.Save();}
    public void Sound(int id){speaker.PlayOneShot(sounds[id]);}
}
