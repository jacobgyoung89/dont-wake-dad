#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections;

[DefaultExecutionOrder(1500)]
public class RoomPhotos:MonoBehaviour
{
    public const string Poses="Assets/_Game/Editor/HouseViews.txt";
    public string folder;
    Vector3 position,look;
    bool posing;
    void LateUpdate(){if(posing)transform.SetPositionAndRotation(position,Quaternion.LookRotation(look-position));}
    IEnumerator Start(){
        Directory.CreateDirectory(folder);
        var cam=GetComponent<Camera>();
        yield return null;
        Time.timeScale=0;
        var ui=FindAnyObjectByType<MissionView>().GetComponentInChildren<Canvas>();
        ui.enabled=false;
        var rt=RenderTexture.GetTemporary(1440,810,24);
        var texture=new Texture2D(1440,810,TextureFormat.RGB24,false);
        cam.targetTexture=rt;
        posing=true;
        foreach(string line in File.ReadAllLines(Poses)){
            if(line.Length==0)continue;
            var args=line.Split(' ');

            float F(int i)=>float.Parse(args[i],System.Globalization.CultureInfo.InvariantCulture);
            position=new(F(1),F(2),F(3));look=new(F(4),F(5),F(6));
            yield return null; yield return null;yield return null;
            var prev=RenderTexture.active;RenderTexture.active=rt;
            texture.ReadPixels(new Rect(0,0,1440,810),0,0);texture.Apply();
            File.WriteAllBytes(folder+"/"+args[0]+".png",texture.EncodeToPNG());
            RenderTexture.active=prev;
        }
        cam.targetTexture=null;RenderTexture.ReleaseTemporary(rt);Destroy(texture);
        EditorApplication.ExitPlaymode();
    }
}
#endif
