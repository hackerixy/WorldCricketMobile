using UnityEngine;
using UnityEngine.UI;
namespace WorldCricket {
 public class CricketGameBootstrap : MonoBehaviour {
  CricketMatch match; CricketBall ball; Text hud; bool live;
  void Start() { Application.targetFrameRate = 60; BuildGround(); BuildCamera(); match = gameObject.AddComponent<CricketMatch>(); match.StartInnings(); BuildBall(); BuildHud(); Invoke(nameof(Bowl), 1.2f); }
  void BuildGround() {
   var g=GameObject.CreatePrimitive(PrimitiveType.Cylinder); g.name="Outfield"; g.transform.position=new Vector3(0,-.3f,0); g.transform.localScale=new Vector3(34,.3f,46); g.GetComponent<Renderer>().material.color=new Color(.12f,.38f,.17f);
   var p=GameObject.CreatePrimitive(PrimitiveType.Cube); p.name="Pitch"; p.transform.position=new Vector3(0,.03f,0); p.transform.localScale=new Vector3(3,.06f,20); p.GetComponent<Renderer>().material.color=new Color(.62f,.48f,.29f);
   for(int z=-1;z<=1;z+=2) for(int x=-1;x<=1;x+=2) { var s=GameObject.CreatePrimitive(PrimitiveType.Cylinder); s.transform.position=new Vector3(x*.22f,.48f,z*8.5f); s.transform.localScale=new Vector3(.07f,.48f,.07f); }
  }
  void BuildCamera() { var c=Camera.main; if(!c){var o=new GameObject("Main Camera"); c=o.AddComponent<Camera>(); o.tag="MainCamera";} c.transform.position=new Vector3(0,8,-17); c.transform.rotation=Quaternion.Euler(22,0,0); c.fieldOfView=58; var l=new GameObject("Sun").AddComponent<Light>(); l.type=LightType.Directional; l.intensity=1.2f; l.transform.rotation=Quaternion.Euler(50,-30,0); }
  void BuildBall() { var o=GameObject.CreatePrimitive(PrimitiveType.Sphere); o.name="Cricket Ball"; o.transform.localScale=Vector3.one*.23f; o.GetComponent<Renderer>().material.color=new Color(.65f,.04f,.04f); ball=o.AddComponent<CricketBall>(); ball.OnBoundary += r=>{match.RecordDelivery(r);live=false;Refresh();}; }
  void BuildHud() { var root=new GameObject("HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)); root.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay; var t=new GameObject("Score",typeof(Text)); t.transform.SetParent(root.transform,false); hud=t.GetComponent<Text>(); hud.font=Resources.GetBuiltinResource<Font>("Arial.ttf"); hud.fontSize=28; hud.color=Color.white; hud.alignment=TextAnchor.UpperCenter; var r=hud.rectTransform; r.anchorMin=new Vector2(0,1);r.anchorMax=new Vector2(1,1);r.pivot=new Vector2(.5f,1);r.anchoredPosition=new Vector2(0,-20);r.sizeDelta=new Vector2(0,60);Refresh(); }
  void Refresh(){if(hud)hud.text=$"WORLD CRICKET   {match.Runs}/{match.Wickets}   {match.OversText} overs";}
  void Bowl(){if(match.State==InningsState.Completed)return;ball.Bowl(new Vector3(0,1.1f,8.8f),new Vector3(Random.Range(-.4f,.4f),.1f,-13));live=true;}
  void Update(){bool tap=Input.GetMouseButtonDown(0);if(Input.touchCount>0&&Input.GetTouch(0).phase==TouchPhase.Began)tap=true;if(tap&&live){ball.Hit(new Vector3(Random.Range(-.5f,.5f),.15f,1),Random.Range(13,21));match.RecordDelivery(Random.Range(0,7));live=false;Refresh();Invoke(nameof(Bowl),2.2f);}}
 }
}
