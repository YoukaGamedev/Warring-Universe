using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadingScene : MonoBehaviour {

public int SceneID;
public Image LoadingImage;

void Start () {
	StartCoroutine(AsyncLoad());
}
	
IEnumerator AsyncLoad() {
	AsyncOperation operation = SceneManager.LoadSceneAsync(SceneID);
	while (!operation.isDone) {
	float progress = operation.progress / 0.9f;
	LoadingImage.fillAmount = progress;
	yield return null;
	}
}

}
