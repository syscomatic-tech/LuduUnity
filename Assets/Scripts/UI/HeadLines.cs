using UnityEngine;

public class HeadLines : MonoBehaviour
{
     
     private readonly string[] _names = { "Haider", "Shaun", "Vijay Murli", "Prasanth V", "Mohan Kumar", "Sujoy Das", "RocketGames", "IamTheWinner","Susanth K", "Mohit Agarwal", "TheGuy","Pro Gamer", "Fantastic Four", "Shashank", "Sahil", "Md Irfan", "Zubair", "A Khan" ,"arthav","krishav","viraj","Sathvik","Yuvaan","Daksh","Aarush","Hridhaan","Ivaan","Rihaan","Nirved","Reyansh","Anwit","Aadvik","Saumit","Rudransh","Divyansh","Nivaan","Prayan","Pranith","Jiyaan"};
     private readonly string[] _amount = {"1000","2000","3000","5000","10000","15000","20000","25000","30000","40000","50000"};

     public string GetHeadLine()
     {
          var randomNumber1 = Random.Range(0, _names.Length - 1);
          var randomNumber2 = Random.Range(0, _amount.Length - 1);
          return _names[randomNumber1] + " Won " + _amount[randomNumber2] + "|";
     }
}
