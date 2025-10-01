using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class RadioButtonManager : MonoBehaviour 
{
	private string currentDifficulty = "Easy";
	private Toggle toggleEasy;
	private Toggle toggleMedium;
	private Toggle toggleHard;

	private void Start() {
		toggleEasy   = transform.Find("Toggle_Easy").GetComponent<Toggle>();
		toggleMedium = transform.Find("Toggle_Medium").GetComponent<Toggle>();
		toggleHard   = transform.Find("Toggle_Hard").GetComponent<Toggle>();
	}

	public void PrintNewGroupValue(Toggle sender){
		if (sender.isOn) {
			currentDifficulty = sender.tag;
			print ("option changed to = " + currentDifficulty);

			if (sender.tag == "Easy") {
				toggleMedium.isOn = false;
				toggleHard.isOn   = false;
            } else if (sender.tag == "Medium") {
				toggleEasy.isOn = false;
				toggleHard.isOn = false;
			} else if (sender.tag == "Hard") {
				toggleEasy.isOn   = false;
				toggleMedium.isOn = false;
			}
		}
	}
}
