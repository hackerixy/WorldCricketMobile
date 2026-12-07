using UnityEngine;
using UnityEngine.UI;

namespace WorldCricket {
 public class CricketGameBootstrap : MonoBehaviour {
  CricketMatch match; CricketBall ball; Text hud; Text prompt; bool live; bool swung;
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void AutoStart(){ if(!FindObjectOfType<CricketGameBootstrap>()) new GameObject("World Cricket Game").AddComponent<CricketGameBootstrap>(); }
  void Start(){ Application.targetFrameRate=60; Screen.orientation=ScreenOrientation.LandscapeLeft; BuildGround(); BuildCamera(); match=gameObject.AddComponent<CricketMatch>(); match.StartInnings(); BuildBall(); BuildHud(); Invoke(nameof(Bowl),1.5f); }
  void BuildGround(){
   var g=GameObject.CreatePrimitive(PrimitiveType.Cylinder); g.name="Outfield"; g.transform.position=new Vector3(0,-.3f,0); g.transform.localScale=new Vector3(36,.3f,48); g.GetComponent<Renderer>().material.color=new Color(.12f,.38f,.17f);
   var p=GameObject.CreatePrimitive(PrimitiveType.Cube); p.name="Pitch"; p.transform.position=new Vector3(0,.03f,0); p.transform.localScale=new Vector3(3,.06f,20); p.GetComponent<Renderer>().material.color=new Color(.62f,.48f,.29f);
   for(int z=-1;z<=1;z+=2){ for(int x=-1;x<=1;x+=2){ var s=GameObject.CreatePrimitive(PrimitiveType.Cylinder); s.name="Stump"; s.transform.position=new Vector3(x*.22f,.48f,z*8.5f); s.transform.localScale=new Vector3(.07f,.48f,.07f); } }
   var boundary=GameObject.CreatePrimitive(PrimitiveType.Cylinder); boundary.name="BoundaryMarker"; boundary.transform.position=new Vector3(0,-.12f,0); boundary.transform.localScale=new Vector3(34,.03f,46); boundary.GetComponent<Renderer>().material.color=new Color(.2f,.48f,.22f);
  }
  void BuildCamera(){ var c=Camera.main; if(!c){var o=new GameObject("Main Camera");c=o.AddComponent<Camera>();o.tag="MainCamera";} c.transform.position=new Vector3(0,8,-18); c.transform.rotation=Quaternion.Euler(22,0,0); c.fieldOfView=58; var l=new GameObject("Sun").AddComponent<Light>();l.type=LightType.Directional;l.intensity=1.2f;l.transform.rotation=Quaternion.Euler(50,-30,0); }
  void BuildBall(){var o=GameObject.CreatePrimitive(PrimitiveType.Sphere);o.name="Cricket Ball";o.transform.localScale=Vector3.one*.23f;o.GetComponent<Renderer>().material.color=new Color(.65f,.04f,.04f);ball=o.AddComponent<CricketBall>();ball.OnBoundary+=r=>{if(live){match.RecordDelivery(r);live=false;Refresh();NextBall();}};}
  void BuildHud(){var root=new GameObject("HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;hud=MakeText(root.transform,"SCORE",30,new Vector2(0,1),new Vector2(1,1),new Vector2(0,-20),new Vector2(0,60));prompt=MakeText(root.transform,"TAP TO PLAY",22,new Vector2(.25f,0),new Vector2(.75f,0),new Vector2(0,35),new Vector2(0,55));Refresh();}
  Text MakeText(Transform parent,string value,int size,Vector2 amin,Vector2 amax,Vector2 pos,Vector2 dims){var o=new GameObject(value,typeof(Text));o.transform.SetParent(parent,false);var t=o.GetComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.fontSize=size;t.color=Color.white;t.alignment=TextAnchor.MiddleCenter;t.text=value;var r=t.rectTransform;r.anchorMin=amin;r.anchorMax=amax;r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=dims;return t;}
  void Refresh(){if(hud)hud.text=$"WORLD CRICKET  |  {match.Runs}/{match.Wickets}   {match.OversText} overs";if(prompt)prompt.text=match.State==InningsState.Completed?"INNINGS COMPLETE":"TAP TO HIT";}
  void Bowl(){if(match.State==InningsState.Completed){Refresh();return;}swung=false;live=true;ball.Bowl(new Vector3(0,1.1f,8.8f),new Vector3(Random.Range(-.35f,.35f),.1f,-12.5f));}
  void NextBall(){if(match.State!=InningsState.Completed)Invoke(nameof(Bowl),2f);else Refresh();}
  void Update(){bool tap=Input.GetMouseButtonDown(0);if(Input.touchCount>0&&Input.GetTouch(0).phase==TouchPhase.Began)tap=true;if(tap&&live&&!swung){swung=true;ball.Hit(new Vector3(Random.Range(-.55f,.55f),.16f,1),Random.Range(14f,21f));int scored=Random.Range(0,4);match.RecordDelivery(scored);live=false;Refresh();NextBall();}}
 }
}
