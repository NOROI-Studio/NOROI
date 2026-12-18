using UnityEngine;
namespace Noroi {
[CreateAssetMenu(menuName="NOROI/Capítulo")]
public class ChapterData : ScriptableObject {
 public string[] attributes={"Poder espiritual","Força marcial","Proteção","Resistência","Agilidade","Técnica","Afinidade espectral","Poder demoníaco","Distorção"};
 public string[] classes={"Portador do Ofuda","Filho da Maldição","Eco Consciente"};
 public string[] stories=(string[])Kurohana.Stories.Clone();
 public int affinity;
}
}
