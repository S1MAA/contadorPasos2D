using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Switch : MonoBehaviour
{

	public Image On;
	public Image Off;
	int index;

	void Start()
	{

	}


	void Update()
    {
        if (index == 1)
        {
            AudioListener.volume = 0f;
        }
        else if (index == 0)
        {
			AudioListener.volume = 1f;
        }
    }

	public void ON()
	{

		index = 1;
		Off.gameObject.SetActive(true);
		On.gameObject.SetActive(false);
	}


	public void OFF()
	{

		index = 0;
		On.gameObject.SetActive(true);
		Off.gameObject.SetActive(false);
	}
}