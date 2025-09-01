using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StuffGenerator : MonoBehaviour {

	public GameObject[] Stuff;
	public float minY;
	public float maxY;
	public float  minSpeed;
	public float maxSpeed;
	public float minScale;
	public float maxScale;
	public Color[] Color;
	public float Interval;
	float DestroyLinePlus;
	public string PlayorNot;
	public int ColorNum;
	public int ColorNum1;
	public int ColorNum2;
	float RotationStuff;
	float minRotation;
	float maxRotation;

	void Start () {
		if(PlayorNot == "Menu") {
		DestroyLinePlus = PlayerPrefs.GetFloat("DestroyLinePlus", 12);
		GameObject.Find("GeneratorStar").GetComponent<Transform>().position = new Vector2(DestroyLinePlus,0);
		GameObject.Find("GeneratorMeteorites").GetComponent<Transform>().position = new Vector2(DestroyLinePlus,0);
		}
		if(PlayorNot == "Play") {
		DestroyLinePlus = PlayerPrefs.GetFloat("DestroyLinePlus", 12);
		GameObject.Find("GeneratorStar").GetComponent<Transform>().position = new Vector2(DestroyLinePlus,0);
		GameObject.Find("GeneratorMeteorites_Up").GetComponent<Transform>().position = new Vector2(DestroyLinePlus,0);
		GameObject.Find("GeneratorStars_Up").GetComponent<Transform>().position = new Vector2(DestroyLinePlus,0);
		GameObject.Find("GeneratorStars_Down").GetComponent<Transform>().position = new Vector2(DestroyLinePlus,0);
		GameObject.Find("GeneratorMeteorites_Down").GetComponent<Transform>().position = new Vector2(DestroyLinePlus,0);
		}
		ColorNum = PlayerPrefs.GetInt("ColorSelectMenu", 0);
		InvokeRepeating("Spawn",0,Interval);
	}

	public void UpdateStuff () {
		Start();
	}

	void Spawn() {
		if(PlayorNot == "Play") {
		GameObject stuff = Stuff[Random.Range(0,Stuff.Length)];
		Vector2 pos = new Vector2(transform.position.x,Random.Range(minY,maxY));
		float scl = Random.Range(minScale,maxScale);
		Vector3 scale = new Vector3(scl,scl,scl);
		float speed = Random.Range(minSpeed,maxSpeed);
		
		Color color = Color[Random.Range(ColorNum1,ColorNum2)];

		GameObject s = Instantiate(stuff,pos,Quaternion.identity) as GameObject;
		s.GetComponent<MoveObject>().Speed = speed;
		s.transform.localScale = scale;
		s.GetComponent<SpriteRenderer>().color = color;
		}

		if(PlayorNot == "Menu") {
		GameObject stuff = Stuff[Random.Range(0,Stuff.Length)];
		Vector2 pos = new Vector2(transform.position.x,Random.Range(minY,maxY));
		float scl = Random.Range(minScale,maxScale);
		Vector3 scale = new Vector3(scl,scl,scl);
		float speed = Random.Range(minSpeed,maxSpeed);

		ColorNum = PlayerPrefs.GetInt("ColorSelectMenu", 0);
		Color color = Color[ColorNum];

		GameObject s = Instantiate(stuff,pos,Quaternion.identity) as GameObject;
		s.GetComponent<MoveObject>().Speed = speed;
		s.transform.localScale = scale;
		s.GetComponent<SpriteRenderer>().color = color;
		}
	}
}
