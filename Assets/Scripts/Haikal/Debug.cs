using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Haikal
{
    public class Debug : MonoBehaviour
    {


        public void LoadTestLevel()
        {
            FindObjectOfType<MainMenu>().NewGame();
        }
    }
}

