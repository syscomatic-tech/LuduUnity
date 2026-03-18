using UnityEngine;

public class PhonePePlugin : MonoBehaviour
{
     private const string PluginName = "com.vrdevelopers.phonepeplugin.PluginInstance";
        private AndroidJavaObject _pluginInstance;

        private void Start()
        {
             var unityClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
             var unityActivity = unityClass.GetStatic<AndroidJavaObject>("currentActivity");
             
             _pluginInstance = new AndroidJavaObject(PluginName);
             _pluginInstance.CallStatic("ReceivedUnityActivity", unityActivity);
             
              // Invoke(nameof(StartPayment),5f);
         }
        
        private void StartPayment()
        {
            if(Application.platform == RuntimePlatform.Android)
                _pluginInstance.Call("StartPayment");
        }


         private void Toast()
         {
             if(Application.platform == RuntimePlatform.Android)
                 _pluginInstance.Call("Toast","Testing Successful");
         }
}
