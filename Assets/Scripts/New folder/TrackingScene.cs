using Tobii.Research.Unity;
using UnityEngine;
using UnityEngine.UI;

namespace Match3
{

    namespace Tobii.Research.Unity.Examples
    {
        public class TrackingScene : MonoBehaviour
        {
            //[SerializeField]
            //[Tooltip("Attach text object here.")]
            //private Text _text;
            private EyeTracker _eyeTracker;
            private GazeTrail _gazeTrail;
            private ScreenBasedSaveData _saveData;

            private Transform _latestHitObject;

            // Start is called once before the first execution of Update after the MonoBehaviour is created
            void Start()
            {
                // Cache our prefab scripts.
                _eyeTracker = EyeTracker.Instance;
                _gazeTrail = GazeTrail.Instance;
                _saveData = ScreenBasedSaveData.Instance;
            }

            // Update is called once per frame
            void Update()
            {
                // We are expecting to have all objects.
                if (!_eyeTracker || !_gazeTrail  || !_saveData )
                {
                    return;
                }

                // Thin out updates a bit.
                if (Time.frameCount % 6 != 0)
                {
                    return;
                }

                
                Debug.LogWarning(_eyeTracker.LatestProcessedGazeData.CombinedGazeRayScreen.GetPoint(10));

                //// Create an informational string.
                //var info = string.Format("<color=yellow>{0}\nLatest hit object: {1}\nCalibration in progress: {2}\nSaving data: {3}\nPositioning guide visible: {4}</color>",
                //    string.Format("L: {0}\nR: {1}",
                //        _eyeTracker.LatestProcessedGazeData.Left.GazeOriginValid ? _eyeTracker.LatestProcessedGazeData.Left.GazeRayScreen.ToString() : "No gaze",
                //        _eyeTracker.LatestProcessedGazeData.Right.GazeOriginValid ? _eyeTracker.LatestProcessedGazeData.Right.GazeRayScreen.ToString() : "No gaze"),
                //    _gazeTrail.LatestHitObject != null ? _gazeTrail.LatestHitObject.name : "Nothing",
                //    _saveData.SaveData ? "Yes" : "No");

                //_text.text = info;

                //validations need to go back in (gazetrailbase)
                Ray ray = _eyeTracker.LatestProcessedGazeData.CombinedGazeRayScreen;


                RaycastHit hit;
                if (Physics.Raycast(ray, out hit))
                {

                    _latestHitObject = hit.transform;
                }
                else
                {
                    _latestHitObject = null;
                }


                Debug.Log(_latestHitObject.transform.position.ToString());

            }
        }
    }
}
