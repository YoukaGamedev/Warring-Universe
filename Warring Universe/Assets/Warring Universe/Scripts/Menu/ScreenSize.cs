using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScreenSize : MonoBehaviour {

	// None
	string ParametersDisplay;
	int W;
	int H;
	int W185;
	int W18;
	int W16;
	int W5;
	int W4;
	int W3;
	int H10;
	int H9;
	int H3;
	int H2;
	int Wsave;
	int Hsave;

void Start () {
		ParametersDisplay = PlayerPrefs.GetString("DisplaySize","NO");
		if(ParametersDisplay == "NO") {
		W = Screen.width;
		H = Screen.height;
		PlayerPrefs.SetInt("Width_Save", W);
		PlayerPrefs.SetInt("Height_Save", H);
		ScreeneSizes();
		}

		W = Screen.width;
		H = Screen.height;
		Wsave = PlayerPrefs.GetInt("Width_Save", 0);
		Hsave = PlayerPrefs.GetInt("Height_Save", 0);

		if(ParametersDisplay != "NO" && W != Wsave && H != Hsave) {
		ScreeneSizes();
		}
}

public void Screen4on3() {
	PlayerPrefs.SetString("DisplaySize","YES");
		PlayerPrefs.SetFloat("DestroyLinePlus",8.5f);
		PlayerPrefs.SetFloat("DestroyLineMinus",-8.5f);
		PlayerPrefs.SetFloat("minY_FlyShip",-3.2f);
		PlayerPrefs.SetFloat("maxY_FlyShip",3.2f);
		PlayerPrefs.SetFloat("minX_FlyShip",-5.8f);
		PlayerPrefs.SetFloat("maxX_FlyShip",5.8f);
}

public void Screen3on2() {
	PlayerPrefs.SetString("DisplaySize","YES");
		PlayerPrefs.SetFloat("DestroyLinePlus",9f);
		PlayerPrefs.SetFloat("DestroyLineMinus",-9f);
		PlayerPrefs.SetFloat("minY_FlyShip",-3.2f);
		PlayerPrefs.SetFloat("maxY_FlyShip",3.2f);
		PlayerPrefs.SetFloat("minX_FlyShip",-6.5f);
		PlayerPrefs.SetFloat("maxX_FlyShip",6.5f);
}	

public void Screen5on3() {
	PlayerPrefs.SetString("DisplaySize","YES");
		PlayerPrefs.SetFloat("DestroyLinePlus",10f);
		PlayerPrefs.SetFloat("DestroyLineMinus",-10f);
		PlayerPrefs.SetFloat("minY_FlyShip",-3.2f);
		PlayerPrefs.SetFloat("maxY_FlyShip",3.2f);
		PlayerPrefs.SetFloat("minX_FlyShip",-7.5f);
		PlayerPrefs.SetFloat("maxX_FlyShip",7.5f);
}	
	
public void Screen16on10() {
	PlayerPrefs.SetString("DisplaySize","YES");
		PlayerPrefs.SetFloat("DestroyLinePlus",9.5f);
		PlayerPrefs.SetFloat("DestroyLineMinus",-9.5f);
		PlayerPrefs.SetFloat("minY_FlyShip",-3.2f);
		PlayerPrefs.SetFloat("maxY_FlyShip",3.2f);
		PlayerPrefs.SetFloat("minX_FlyShip",-7.3f);
		PlayerPrefs.SetFloat("maxX_FlyShip",7.3f);
}

public void Screen16on9() {
	PlayerPrefs.SetString("DisplaySize","YES");
		PlayerPrefs.SetFloat("DestroyLinePlus",10.5f);
		PlayerPrefs.SetFloat("DestroyLineMinus",-10.5f);
		PlayerPrefs.SetFloat("minY_FlyShip",-3.2f);
		PlayerPrefs.SetFloat("maxY_FlyShip",3.2f);
		PlayerPrefs.SetFloat("minX_FlyShip",-7.8f);
		PlayerPrefs.SetFloat("maxX_FlyShip",7.8f);
}

public void Screen18on9() {
	PlayerPrefs.SetString("DisplaySize","YES");
		PlayerPrefs.SetFloat("DestroyLinePlus",11.5f);
		PlayerPrefs.SetFloat("DestroyLineMinus",-11.5f);
		PlayerPrefs.SetFloat("minY_FlyShip",-3.2f);
		PlayerPrefs.SetFloat("maxY_FlyShip",3.2f);
		PlayerPrefs.SetFloat("minX_FlyShip",-8.5f);
		PlayerPrefs.SetFloat("maxX_FlyShip",8.5f);
}

public void Screen185on9() {
	PlayerPrefs.SetString("DisplaySize","YES");
		PlayerPrefs.SetFloat("DestroyLinePlus",12f);
		PlayerPrefs.SetFloat("DestroyLineMinus",-12f);
		PlayerPrefs.SetFloat("minY_FlyShip",-3.2f);
		PlayerPrefs.SetFloat("maxY_FlyShip",3.2f);
		PlayerPrefs.SetFloat("minX_FlyShip",-8.75f);
		PlayerPrefs.SetFloat("maxX_FlyShip",8.75f);
}

public void Screen21on9() {
	PlayerPrefs.SetString("DisplaySize","YES");
		PlayerPrefs.SetFloat("DestroyLinePlus",13.5f);
		PlayerPrefs.SetFloat("DestroyLineMinus",-13.5f);
		PlayerPrefs.SetFloat("minY_FlyShip",-3.2f);
		PlayerPrefs.SetFloat("maxY_FlyShip",3.2f);
		PlayerPrefs.SetFloat("minX_FlyShip",-10.75f);
		PlayerPrefs.SetFloat("maxX_FlyShip",10.75f);
}

void ScreeneSizes() {
	// Width
	W185 = (int)(W/18.5);
	W18 = W/18;
	W16 = W/16;
	W5 = W/5;
	W4 = W/4;
	W3 = W/3;
	// Height
	H10 = H/10;
	H9 = H/9;
	H3 = H/3;
	H2 = H/2;
	
	// 21x9
	if(W == 10240 && H == 4320) Screen21on9();
	if(W == 7680 && H == 3240) Screen21on9();
	if(W == 5120 && H == 2160) Screen21on9();
	if(W == 2560 && H == 1080) Screen21on9();
	if(W == 1920 && H == 810) Screen21on9();
	if(W == 1280 && H == 540) Screen21on9();
	if(W == 1024 && H == 480) Screen21on9();
	// 18.5x9
	if(W185 == H9) Screen185on9();
	// 18x9
	if(W18 == H9) Screen18on9();
	// 16x10
	if(W16 == H10) Screen16on10();
	// 16x9
	if(W == 1366 && H == 768) Screen16on9();
	if(W == 1136 && H == 640) Screen16on9();
	if(W == 854 && H == 480) Screen16on9();
	if(W == 480 && H == 272) Screen16on9();
	if(W16 == H9) Screen16on9();
	// 5x3
	if(W == 1024 && H == 600) Screen5on3();
	if(W == 800 && H == 500) Screen5on3();
	if(W5 == H3) Screen5on3();
	// 3x2
	if(W3 == H2) Screen3on2();
	// 4x3
	if(W4 == H3) Screen4on3();
}

}
