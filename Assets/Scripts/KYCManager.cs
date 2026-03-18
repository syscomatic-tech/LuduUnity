using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using SocketIO;
using System;
public class KYCManager : MonoBehaviour
{
    private SocketIOComponent socket;
    public MenuManager menuManager;
    public UIInput inputFirstName, inputLastName, inputBirth;
    public UILabel lbUploadDesc, lbDocsType, typetext;
    public GameObject LicenseUI;
    public GameObject SelectType_1, SelectType_2, InputComponents, arrowBtm;
    public GameObject[] numberInputList;

    void Start()
    {
        socket = SocketManager.Instance.GetSocketIOComponent();

        socket.On("UPLOAD_LIC_PHOTO_RESULT", OnGetImageUploadResult);
        socket.On("REQ_KYC_RESULT", OnGetInsertKYCResult);
    }
    private void OnDestroy()
    {
        socket.Off("UPLOAD_LIC_PHOTO_RESULT", OnGetImageUploadResult);
        socket.Off("REQ_KYC_RESULT", OnGetInsertKYCResult);
    }
    private void OnEnable()
    {        
        lbDocsType.text = "...";
        typetext.text = "...";        
        lbUploadDesc.text = "";
        InputComponents.SetActive(false);
        LicenseUI.transform.Find("Driving License").Find("On").gameObject.SetActive(false);
        LicenseUI.transform.Find("PanCard").Find("On").gameObject.SetActive(false);
        LicenseUI.transform.Find("VoterCard").Find("On").gameObject.SetActive(false);
        LicenseUI.transform.Find("AadharCard").Find("On").gameObject.SetActive(false);
    }

    private void OnGetInsertKYCResult(SocketIOEvent evt)
    {
        string result = Global.JsonToString(evt.data.GetField("result").ToString(), "\"");
        if(result == "success")
        {
            menuManager.On_MessagePanel("You proceed your KYC successfully");
            PlayerPrefs.SetString("KYC_VERFIY", "PENDING");
            menuManager.Off_KYCPanel();
        }
        else
        {
            menuManager.On_MessagePanel("You already proceed your KYC.");
            return;
        }
    }

    private void OnGetImageUploadResult(SocketIOEvent evt)
    {
        GameManager.Instance.KYCImageURL = Global.JsonToString(evt.data.GetField("photo_url").ToString(), "\"");
        lbUploadDesc.text = "Your License Image Uploaded Successfully.";
    }

    public void Click_Proceed()
    {
        if (GameManager.Instance.KYCImageURL.Length == 0)
        {
            menuManager.On_MessagePanel("Please Upload the License Image");
            return;
        }
        if(lbDocsType.text == "Select Document Type" || inputFirstName.value.Length == 0 || inputLastName.value.Length == 0 || inputBirth.value.Length == 0)
        {
            menuManager.On_MessagePanel("Please Check the Input Field Again");
            return;
        }

        string cardNumber = "";
        switch (lbDocsType.text)
        {
            case "Driving License":
                cardNumber = numberInputList[0].GetComponent<UIInput>().value;
                break;
            case "PanCard":
                cardNumber = numberInputList[1].GetComponent<UIInput>().value;
                break;
            case "VoterCard":
                cardNumber = numberInputList[2].GetComponent<UIInput>().value;
                break;
            case "AadharCard":
                cardNumber = numberInputList[3].GetComponent<UIInput>().value;
                break;
        }

        if(cardNumber == "")
        {
            menuManager.On_MessagePanel("Please Check the Input Field Again");
            return;
        }

        Dictionary<string, string> data = new Dictionary<string, string>();
        data.Add("userid", GameManager.Instance.UserID);
        data.Add("document_number", cardNumber);
        data.Add("first_name", inputFirstName.value);
        data.Add("last_name", inputLastName.value);
        data.Add("dob", inputBirth.value);
        data.Add("document_image", GameManager.Instance.KYCImageURL);
        data.Add("document_type", lbDocsType.text);
        socket.Emit("REQ_KYC_INFO", new JSONObject(data));
    }

   
    public void On_DocumentType()
    {
        if (SelectType_1.activeSelf)
        {
            SelectType_1.SetActive(false);
            arrowBtm.SetActive(true);            
        }
        else
        {
            SelectType_1.SetActive(true);
            arrowBtm.SetActive(false);            
        }            
    }

   
       
    public void On_Type(GameObject docs)
    {
        SelectType_1.SetActive(false);
        for (int i = 0; i < numberInputList.Length; i++)
            numberInputList[i].SetActive(false);

        switch (docs.name)
        {
            case "Driving License":                
                lbUploadDesc.text = "*Please upload front driving license card image.";
                lbDocsType.text = "Driving License";
                typetext.text = "Driving License";
                InputComponents.SetActive(true);
                LicenseUI.transform.Find("Driving License").Find("On").gameObject.SetActive(true);
                LicenseUI.transform.Find("PanCard").Find("On").gameObject.SetActive(false);
                LicenseUI.transform.Find("VoterCard").Find("On").gameObject.SetActive(false);
                LicenseUI.transform.Find("AadharCard").Find("On").gameObject.SetActive(false);

                numberInputList[0].SetActive(true);
                break;
            case "PanCard":                
                lbUploadDesc.text = "*Please upload front PanCard image.";
                lbDocsType.text = "PanCard";
                typetext.text = "PanCard";
                InputComponents.SetActive(true);
                LicenseUI.transform.Find("Driving License").Find("On").gameObject.SetActive(false);
                LicenseUI.transform.Find("PanCard").Find("On").gameObject.SetActive(true);
                LicenseUI.transform.Find("VoterCard").Find("On").gameObject.SetActive(false);
                LicenseUI.transform.Find("AadharCard").Find("On").gameObject.SetActive(false);
                numberInputList[1].SetActive(true);
                break;
            case "VoterCard":                
                lbUploadDesc.text = "*Please upload front VoterCard image.";
                lbDocsType.text = "VoterCard";
                typetext.text = "VoterCard";
                InputComponents.SetActive(true);
                LicenseUI.transform.Find("Driving License").Find("On").gameObject.SetActive(false);
                LicenseUI.transform.Find("PanCard").Find("On").gameObject.SetActive(false);
                LicenseUI.transform.Find("VoterCard").Find("On").gameObject.SetActive(true);
                LicenseUI.transform.Find("AadharCard").Find("On").gameObject.SetActive(false);

                numberInputList[2].SetActive(true);
                break;
            case "AadharCard":                
                lbUploadDesc.text = "*Please upload front AadharCard image.";
                lbDocsType.text = "AadharCard";
                typetext.text = "AadharCard";
                InputComponents.SetActive(true);
                LicenseUI.transform.Find("Driving License").Find("On").gameObject.SetActive(false);
                LicenseUI.transform.Find("PanCard").Find("On").gameObject.SetActive(false);
                LicenseUI.transform.Find("VoterCard").Find("On").gameObject.SetActive(false);
                LicenseUI.transform.Find("AadharCard").Find("On").gameObject.SetActive(true);

                numberInputList[3].SetActive(true);
                break;
        }
    }

    private void Update()
    {
        if(InputComponents.activeSelf && SelectType_1.activeSelf)
            transform.Find("InputComponents").GetComponent<Transform>().localPosition = new Vector2(0, 122);
        else
            transform.Find("InputComponents").GetComponent<Transform>().localPosition = new Vector2(0, 372);
    }
}
