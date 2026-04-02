using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Task1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public List<string> FirstNames;
    public List<string> LastInitals;
    public Queue<string> LogInQueue = new Queue<string>();

    public void Awake()
    {
        LastInitals.Add("A");
        LastInitals.Add("B");
        LastInitals.Add("C");
        LastInitals.Add("D");
        LastInitals.Add("E");
        LastInitals.Add("F");
        LastInitals.Add("G");
        LastInitals.Add("H");
        LastInitals.Add("I");
        LastInitals.Add("J");
        LastInitals.Add("K");
        LastInitals.Add("L");
        LastInitals.Add("M");
        LastInitals.Add("N");
        LastInitals.Add("O");
        LastInitals.Add("P");
        LastInitals.Add("Q");
        LastInitals.Add("R");
        LastInitals.Add("S");
        LastInitals.Add("T");
        LastInitals.Add("U");
        LastInitals.Add("V");
        LastInitals.Add("W");
        LastInitals.Add("X");
        LastInitals.Add("Y");
        LastInitals.Add("Z");

        FirstNames.Add("James");
        FirstNames.Add("Mary");
        FirstNames.Add("Michael");
        FirstNames.Add("Patricia");
        FirstNames.Add("John");
        FirstNames.Add("Jennifer");
        FirstNames.Add("Robert");
        FirstNames.Add("Linda");
        FirstNames.Add("David");
        FirstNames.Add("Elizabeth");
        FirstNames.Add("William");
        FirstNames.Add("Barbra");
        FirstNames.Add("Richard");
        FirstNames.Add("Susan");
        FirstNames.Add("Joseph");
        FirstNames.Add("Jessica");
        FirstNames.Add("Thomas");
        FirstNames.Add("Karen");
        FirstNames.Add("Christopher");
        FirstNames.Add("Sarah");
        FirstNames.Add("Charles");
        FirstNames.Add("Lisa");
        FirstNames.Add("Daniel");
        FirstNames.Add("Nancey");
        FirstNames.Add("Matthew");
        FirstNames.Add("Sandra");
        FirstNames.Add("Anthony");
        FirstNames.Add("Ashley");
        FirstNames.Add("Mark");
        FirstNames.Add("Emily");
    }
    public void Start()
    {   
        StartQueue();
        //make adding players slower than removing???
    }
    public void StartQueue()
    {
        
        for (int i = 0; i < 6; i++) 
        {
            int randomFirst = Random.Range(0, FirstNames.Count);
            int randomlast = Random.Range(0, LastInitals.Count);
            
            LogInQueue.Enqueue(FirstNames[randomFirst]+" "+ LastInitals[randomlast]);
        }
        Debug.Log("Initial login queue created. There are 5 players in the queue:" + string.Join(", ", LogInQueue));
        StartCoroutine(AddtoQueue());
        StartCoroutine(RemovefromQueue());
    }

    IEnumerator AddtoQueue()
    {
        while (true) 
        {
            yield return new WaitForSeconds(4f);
            int randomFirst = Random.Range(0, FirstNames.Count);
            int randomlast = Random.Range(0, LastInitals.Count);

            LogInQueue.Enqueue(FirstNames[randomFirst] + " " + LastInitals[randomlast]);
            Debug.Log((FirstNames[randomFirst] + " " + LastInitals[randomlast]+" is trying to login and added to the login queue."));
        }
    }
    IEnumerator RemovefromQueue()
    {
        while (true) 
        {
            yield return new WaitForSeconds(2f);
            if (LogInQueue.Count > 0)
            {
                Debug.Log(LogInQueue.Peek() + " is now inside the game.");
                LogInQueue.Dequeue();
            }
            if (LogInQueue.Count < 1)
            {
                Debug.Log("Login server is idle. No players are waiting.");
            }
        }

    }

}
