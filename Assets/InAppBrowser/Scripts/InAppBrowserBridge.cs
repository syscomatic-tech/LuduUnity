using UnityEngine;
using System.Collections;
using UnityEngine.Events;
using UnityEngine.UI;
public class InAppBrowserBridge : MonoBehaviour {

	[System.Serializable]
	public class BrowserLoadingCallback: UnityEvent<string> {
		
	}

	[System.Serializable]
	public class BrowserLoadingWithErrorCallback: UnityEvent<string, string> {
		
	}

	public BrowserLoadingCallback onJSCallback = new BrowserLoadingCallback();

	public BrowserLoadingCallback onBrowserFinishedLoading = new BrowserLoadingCallback();

	public BrowserLoadingCallback onBrowserStartedLoading = new BrowserLoadingCallback();

	public BrowserLoadingWithErrorCallback onBrowserFinishedLoadingWithError = new BrowserLoadingWithErrorCallback();

	public UnityEvent onBrowserClosed = new UnityEvent();

	public UnityEvent onAndroidBackButtonPressed = new UnityEvent();

	void OnBrowserJSCallback(string callback) {
		Debug.Log("InAppBrowser: JS Message: " + callback);
		onJSCallback.Invoke(callback);
	}

    public MenuManager menuManager;
	void OnBrowserFinishedLoading(string url) {
		Debug.Log("InAppBrowser: FinishedLoading " + url);
		onBrowserFinishedLoading.Invoke(url);
        string successURL = "https://cic.ludomagic.in" + "/payment/success";
        string failURL = "https://cic.ludomagic.in" + "/payment/failed";

        if (url == successURL)
        {   
            InAppBrowser.CloseBrowser();
            Debug.Log("Add money ");
            Debug.Log("InAppBrowser: FinishedLoading " + url);
            menuManager.On_Home();
        }
        else if (url == failURL)
        {            
            InAppBrowser.CloseBrowser();
            menuManager.On_Home();
        }
    }

	void OnBrowserStartedLoading(string url) {
		Debug.Log("InAppBrowser: StartedLoading " + url);
		onBrowserFinishedLoading.Invoke(url);
	}

	void OnBrowserFinishedLoadingWithError(string urlAndError) {
		Debug.Log("InAppBrowser: FinishedLoading With Error " + urlAndError);
		string[] parts = urlAndError.Split(',');
		Debug.Log("URL:"+parts[0]);
		Debug.Log("ERROR:"+parts[1]);
		onBrowserFinishedLoadingWithError.Invoke(parts[0], parts[1]);
	}

	void OnBrowserClosed() {
		Debug.Log("InAppBrowser: Closed");
		onBrowserClosed.Invoke();
	}

	void OnAndroidBackButtonPressed() {
		Debug.Log("InAppBrowser: Android back button pressed");
		onAndroidBackButtonPressed.Invoke();
	}
}
