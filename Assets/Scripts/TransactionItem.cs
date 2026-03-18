using UnityEngine;

public class TransactionItem : MonoBehaviour
{
    Transform parentTrans;
    public GameObject _thisObject;
    public GameObject _parent;
    public RectTransform rect;
    void Start()
    {
        parentTrans = transform.parent;
        withdrawHistoryContent = transform.parent.gameObject;
    }
    public int Dates = 0; 
    public int Day , Tim,Y,Month;
    public void GetDate( int d , string m , int t, int year)
    {
        Day = d;
        Month = ReturnMonthNUmber( m);
        Tim = t;
        Y  = year;

        if (Y == 2024)
            Y = 30000;
        if (Y == 2023)
            Y = 80000;
       
        // Dates =  Y - (d*10) - Month - t ;
        Dates =  (Y*535680) - (Month*44640) - (d*1440) - t; 
    }

    private static int ReturnMonthNUmber(string mo)
    {
        var num = 0;
        switch (mo)
        {
            case "Jan":
                num = 1;
                break;
            case "Feb":
                num = 2;
                break;
            case "Mar":
                num = 3;
                break;
            case "Apr":
                num = 4;
                break;
            case "May":
                num = 5;
                break;
            case "Jun":
                num = 6;
                break;
            case "Jul":
                num = 7;
                break;
            case "Aug":
                num = 8;
                break;
            case "Sep":
                return 9;
            case "Oct":
                num = 10;
                break;
            case "Nov":
                num = 11;
                break;
            case "Dec":
                num = 12;
                break;
        }
        return num;
    }

    private GameObject _tempObject;
    public GameObject withdrawHistoryContent;
   
    [SerializeField] private GameObject onImage;
    [SerializeField] private GameObject offImage;
    private UIPanel _panelImage;
    private bool _buttonIsOn;

    private void Awake()
    {
        _panelImage = GetComponent<UIPanel>();
    }

    private bool GetStatus()
    {
        return _buttonIsOn;
    }

    private void ToggleTransactionItem(bool status)
    {
        if(status == _buttonIsOn) return;
        
        if (status)
        {
            _buttonIsOn = true;
            _panelImage.depth++;
            
            onImage.SetActive(true);
            transform.Find("parent").Find("off").Find("arrow").gameObject.SetActive(false);
           
            _tempObject = Instantiate(gameObject, transform.parent);
            Destroy(_tempObject.transform.GetChild(0).GetChild(1).gameObject);
            
            _tempObject.transform.SetSiblingIndex(transform.GetSiblingIndex()+1);
            withdrawHistoryContent.GetComponent<UIGrid>().enabled = true;
        }
        else
        {
            _buttonIsOn = false;
            onImage.SetActive(false);
            transform.Find("parent").Find("off").Find("arrow").gameObject.SetActive(true);
            _panelImage.depth--;
            
            Destroy(_tempObject);
            withdrawHistoryContent.GetComponent<UIGrid>().enabled = true;
        }
    }

    public void Click_TransactionOn()
    {
        if (GetStatus() == false)
        {
            TurnOffAll();
        }
        ToggleTransactionItem(!_buttonIsOn);
    }

    private void TurnOffAll()
    {
        var itemParent = transform.parent;

        foreach (Transform item in itemParent)
        {
            var transactionItem = item.GetComponent<TransactionItem>();

            if (transactionItem.GetStatus())
            {
                transactionItem.ToggleTransactionItem(false);
            }
        }
    }
}
