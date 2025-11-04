using TMPro;

using UnityEngine;
using UnityEngine.UI;

public class SliderScript : MonoBehaviour {
	public Slider slider;

	public TMP_Text valueTitle;

	public void ChangeTitleValue() {
		valueTitle.text = $"{slider.value}x{slider.value}";
	}
}