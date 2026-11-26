using UnityEngine;

public class Tests : MonoBehaviour
{
    public int MyInt;

    public float MyFloat;

    private string MyString;

    public bool MyBool;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MyInt = 1;
        MyFloat = 123f;
        MyString = "Hello World";
        MyBool = true;

    }

    // Update is called once per frame
    void Update()
    {
        MyInt = MyInt + 1;
        MyFloat = 123f;
        MyString = "Hello World";
        MyBool = !MyBool;

    }
}
