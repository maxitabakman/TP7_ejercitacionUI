using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class num_menos_1 : MonoBehaviour
{
   public TMP_InputField input;
   public TextMeshProUGUI txt_num;
   public float resultado;
   public int cantidad;
    void Start()
    {
      txt_num.gameObject.SetActive(false);  
      cantidad=0;
    }
public void mostrarresultados(){
   resultado=float.Parse(input.text);
cantidad=cantidad+1;
resultado=resultado-cantidad;
   if (float.Parse(input.text) ==cantidad){
    txt_num.text=(0).ToString();
   }
    else if (resultado>0){
   txt_num.text=(resultado).ToString();
   txt_num.gameObject.SetActive(true); }
}}
