using UnityEngine;
using UnityEngine.UI;

public class ControlFuentes : MonoBehaviour
{
    public Text texto; // Arrastra aquí el Text que quieres cambiar
    public Font nuevaFuente; // Arrastra la fuente que quieres usar

    public void CambiarFuente()
    {
        if (texto != null && nuevaFuente != null)
        {
            texto.font = nuevaFuente;
            Debug.Log("Fuente cambiada correctamente");
        }
    }
}
