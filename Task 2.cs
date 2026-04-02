using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Task2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public string[] Names = {"James", "Mary", "Michael", "Patricia", "John", "Jennifer", "Robert",
        "Linda", "David", "Elizabeth", "William", "Barbra", "Richard", "Susan", "Joeseph", "Jessica", "Thomas", "Karen", "Christopher", "Sarah", "Charles", "Lisa",
        "Daniel", "Nancey", "Matthew", "Sandra", "Anthony", "Ashley", "Mark", "Emily"};
    public List<string> NameList;
    public HashSet<string> hashSeen = new HashSet<string>();
    public HashSet<string> hashDupe = new HashSet<string>();
    private void Start()
    {
        for (int i = 0; i < 15; i++)
        {
            int randomNum = Random.Range(0, Names.Length);
            NameList.Add(Names[randomNum]);
        }
        Debug.Log("Created the name array: " + string.Join(", ", NameList));
        DetectDupes();
    }
    public void DetectDupes()
    {
        //Create an empty HashSet called seen and another called duplicates.
        //Iterate over the name array: If seen.Add(name) returns false, the name was already in the set, add it to duplicates.Otherwise, the name is new, it gets added to seen automatically.
        foreach (string name in NameList)
        {
            if (!hashSeen.Add(name))
            {
                hashDupe.Add(name);
                
            }
        }
        Results();
    }
    public void Results()
    {
        //If duplicates were found, log each one: "The array has duplicate names: Carol, Adam."
        //If no duplicates were found, log: "The array has no duplicate names."
        if (hashDupe.Count > 0)
        {
            Debug.Log("The array has duplicate names: " + string.Join(", ", hashDupe));
        }
        else
        {
            Debug.Log("The array has no duplicate names.");
        }

    }
}
