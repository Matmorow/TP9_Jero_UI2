using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SumaDeNumeros : MonoBehaviour
{
    public TMP_InputField Txt_InputNum1;
    public TMP_InputField Txt_InputNum2;
    public TextMeshProUGUI Txt_Resultado;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
     public void Sumar()
    {

    int resultado;
    int num1 = int.Parse(Txt_InputNum1.text);
    int num2 = int.Parse(Txt_InputNum2.text);
    resultado = num1 + num2;
    Txt_Resultado.text = (num1 + num2).ToString();
    Txt_Resultado.text = "El resultado es " + resultado.ToString();
    }
}
