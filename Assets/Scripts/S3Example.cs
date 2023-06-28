//
// Copyright 2014-2015 Amazon.com, 
// Inc. or its affiliates. All Rights Reserved.
// 
// Licensed under the AWS Mobile SDK For Unity 
// Sample Application License Agreement (the "License"). 
// You may not use this file except in compliance with the 
// License. A copy of the License is located 
// in the "license" file accompanying this file. This file is 
// distributed on an "AS IS" BASIS, WITHOUT WARRANTIES OR 
// CONDITIONS OF ANY KIND, express or implied. See the License 
// for the specific language governing permissions and 
// limitations under the License.
//

using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.Runtime;
using System.IO;
using System;
using Amazon.S3.Util;
using System.Collections.Generic;
using Amazon.CognitoIdentity;
using Amazon;

namespace AWSSDK.Examples
{
    public class S3Example : MonoBehaviour
    {
        public string IdentityPoolId = "";
        public string CognitoIdentityRegion = RegionEndpoint.USEast1.SystemName;
        private RegionEndpoint _CognitoIdentityRegion
        {
            get { return RegionEndpoint.GetBySystemName(CognitoIdentityRegion); }
        }
        public string S3Region = RegionEndpoint.USEast1.SystemName;
        private RegionEndpoint _S3Region
        {
            get { return RegionEndpoint.GetBySystemName(S3Region); }
        }
        public string S3BucketName = null;
        public string SampleFileName = null;
        public Button GetBucketListButton = null;
        public Button PostBucketButton = null;
        public Button GetObjectsListButton = null;
        public Button DeleteObjectButton = null;
        public Button GetObjectButton = null;
        public Text ResultText = null;

        //[SerializeField] private Texture2D rawImage;
        [SerializeField] private RawImage rawImage;
        public Button PostImageButton;

        public ImageDisplay displayImage;


        public Button button; // Assign the Button in the Inspector
        public Transform parent; // Assign the parent object in the Inspector

        void Start()
        {
            button.onClick.AddListener(DestroyChildren);


            UnityInitializer.AttachToGameObject(this.gameObject);
            //100000hour for a missing line
            AWSConfigs.HttpClient = AWSConfigs.HttpClientOption.UnityWebRequest;
            GetBucketListButton.onClick.AddListener(() => { GetBucketList(); });
            //PostBucketButton.onClick.AddListener(() => { PostObject(); });
            GetObjectsListButton.onClick.AddListener(() => { GetObjects(); });
            //DeleteObjectButton.onClick.AddListener(() => { DeleteObject(); });
            //GetObjectButton.onClick.AddListener(() => { GetObject(); });
            PostImageButton.onClick.AddListener(() => { SaveAndUploadImage(rawImage); });
        }
        private void DestroyChildren()
        {
            GetObjectsListButton.gameObject.SetActive(true);
            button.gameObject.SetActive(false);
            foreach (Transform child in parent)
            {
                Destroy(child.gameObject);
            }
        }

        private void OnDestroy()
        {
            button.onClick.RemoveListener(DestroyChildren);
        }


        #region private members

        private IAmazonS3 _s3Client;
        private AWSCredentials _credentials;

        private AWSCredentials Credentials
        {
            get
            {
                if (_credentials == null)
                    _credentials = new CognitoAWSCredentials(IdentityPoolId, _CognitoIdentityRegion);
                return _credentials;
            }
        }

        private IAmazonS3 Client
        {
            get
            {
                if (_s3Client == null)
                {
                    _s3Client = new AmazonS3Client(Credentials, _S3Region);
                }
                //test comment
                return _s3Client;
            }
        }

        #endregion

        #region Get Bucket List
        /// <summary>
        /// Example method to Demostrate GetBucketList
        /// </summary>
        public void GetBucketList()
        {
            ResultText.text = "Fetching all the Buckets";
            Client.ListBucketsAsync(new ListBucketsRequest(), (responseObject) =>
            {
                ResultText.text += "\n";
                if (responseObject.Exception == null)
                {
                    ResultText.text += "Got Response \nPrinting now \n";
                    responseObject.Response.Buckets.ForEach((s3b) =>
                    {
                        ResultText.text += string.Format("bucket = {0}, created date = {1} \n", s3b.BucketName, s3b.CreationDate);
                    });
                }
                else
                {
                    ResultText.text += "Got Exception \n";
                }
            });
        }

        #endregion

        /// <summary>
        /// Get Object from S3 Bucket
        /// </summary>
        private void GetObject()
        {
            ResultText.text = string.Format("fetching {0} from bucket {1}", SampleFileName, S3BucketName);
            Client.GetObjectAsync(S3BucketName, SampleFileName, (responseObj) =>
            {
                string data = null;
                var response = responseObj.Response;
                Debug.Log("starting get qwe");
                Debug.Log(response);
                if (response.ResponseStream != null)
                {
                    Debug.Log("qwe");
                    using (StreamReader reader = new StreamReader(response.ResponseStream))
                    {
                        data = reader.ReadToEnd();
                    }

                    ResultText.text += "\n";
                    ResultText.text += data;
                }
                else
                {
                    Debug.Log("asd");
                }
                Debug.Log("ending get qwe");
            });
        }

        /// <summary>
        /// Post Object to S3 Bucket. 
        /// </summary>
        /*public void PostObject()
        {
            ResultText.text = "Retrieving the file";

            string fileName = GetFileHelper();
             
            var stream = new FileStream(Application.persistentDataPath + Path.DirectorySeparatorChar + fileName, FileMode.Open, FileAccess.Read, FileShare.Read);

            ResultText.text += "\nCreating request object";
            var request = new PostObjectRequest()
            {
                Bucket = S3BucketName,
                Key = fileName,
                InputStream = stream,
                CannedACL = S3CannedACL.Private
            };

            ResultText.text += "\nMaking HTTP post call";

            Client.PostObjectAsync(request, (responseObj) =>
            {
                if (responseObj.Exception == null)
                {
                    ResultText.text += string.Format("\nobject {0} posted to bucket {1}", responseObj.Request.Key, responseObj.Request.Bucket);
                }
                else
                {
                    ResultText.text += "\nException while posting the result object";
                    ResultText.text += string.Format("\n receieved error {0}", responseObj.Response.HttpStatusCode.ToString());
                }
            });
        }*/

        public void SaveAndUploadImage(RawImage rawImage1)
        {
            if (rawImage1 == null)
            {
                ResultText.text = "Please assign an image in the editor.";
                return;
            }

            Texture2D imageTexture = rawImage1.texture as Texture2D;
            byte[] imageBytes = imageTexture.EncodeToPNG();

            // Generate a unique file name using the current timestamp and a GUID
            string timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            string uniqueId = Guid.NewGuid().ToString("N").Substring(0, 8);
            string fileName = $"image_{timestamp}_{uniqueId}.png";

            string filePath = Path.Combine(Application.persistentDataPath, fileName);

            // Save the image as a PNG file on the local machine
            File.WriteAllBytes(filePath, imageBytes);

            // Upload the image to S3 using the PostObject method
            PostObject(filePath);
        }

        public void PostObject(string filePath)
        {
            ResultText.text = "Retrieving the file";

            string fileName = Path.GetFileName(filePath);
            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            ResultText.text += "\nCreating request object";
            var request = new PostObjectRequest()
            {
                Bucket = S3BucketName,
                Key = fileName,
                InputStream = stream,
                CannedACL = S3CannedACL.Private,
                Region = _S3Region
            };

            ResultText.text += "\nMaking HTTP post call";

            Client.PostObjectAsync(request, async (responseObj) =>
            {
                //var Key1 = await responseObj.Request.Key;
                if (responseObj.Exception == null)
                {
                    Debug.Log("if");
                    ResultText.text += string.Format("\nobject {0} posted to bucket {1}", responseObj.Request.Key, responseObj.Request.Bucket);
                }
                else
                {
                    Debug.Log("if2");
                    ResultText.text += "\nException while posting the result object";
                    ResultText.text += string.Format("\n received error {0}", responseObj.Response.HttpStatusCode.ToString());
                }
                ResultText.text += "\nDone";
            });
        }


        /// <summary>
        /// Get Objects from S3 Bucket
        /// </summary>
        public void GetObjects()
        {
            GetObjectsListButton.gameObject.SetActive(false);
            button.gameObject.SetActive(true);
            ResultText.text = "Fetching all the Objects from " + S3BucketName;

            var request = new ListObjectsRequest()
            {
                BucketName = S3BucketName
            };

            Client.ListObjectsAsync(request, (responseObject) =>
            {
                ResultText.text += "\n";
                if (responseObject.Exception == null)
                {
                    ResultText.text += "Got Response \nPrinting now \n";
                    responseObject.Response.S3Objects.ForEach((o) =>
                    {
                        ResultText.text += string.Format("{0}\n", o.Key);
                        DownloadAndSaveImage(o.Key);
                        //displayImage.DisplayDownloadedImages();
                    });
                    displayImage.DisplayDownloadedImages();
                }
                else
                {
                    ResultText.text += "Got Exception \n";
                }
            });
        }

        public void DownloadAndSaveImage(string objectName)
        {
            ResultText.text = string.Format("Fetching {0} from bucket {1}", objectName, S3BucketName);
            Client.GetObjectAsync(S3BucketName, objectName, (responseObj) =>
            {
                var response = responseObj.Response;
                if (response.ResponseStream != null)
                {
                    using (Stream responseStream = response.ResponseStream)
                    {
                        // Read the image data from the response stream
                        byte[] imageData = ReadStream(responseStream);

                        if (imageData != null)
                        {
                            // Save the image to the local machine or phone memory
                            string filePath = Path.Combine(Application.persistentDataPath, objectName);
                            File.WriteAllBytes(filePath, imageData);
                            ResultText.text += $"\nImage {objectName} downloaded and saved to {filePath}";
                        }
                        else
                        {
                            ResultText.text += "\nFailed to download the image.";
                        }
                    }
                }
                else
                {
                    ResultText.text += "\nFailed to fetch the image from the S3 bucket.";
                }
            });
        }

        private byte[] ReadStream(Stream input)
        {
            using (var memoryStream = new MemoryStream())
            {
                input.CopyTo(memoryStream);
                return memoryStream.ToArray();
            }
        }


        /// <summary>
        /// Delete Objects in S3 Bucket
        /// </summary>
        public void DeleteObject()
        {
            ResultText.text = string.Format("deleting {0} from bucket {1}", SampleFileName, S3BucketName);
            List<KeyVersion> objects = new List<KeyVersion>();
            objects.Add(new KeyVersion()
            {
                Key = SampleFileName
            });

            var request = new DeleteObjectsRequest()
            {
                BucketName = S3BucketName,
                Objects = objects
            };

            Client.DeleteObjectsAsync(request, (responseObj) =>
            {
                ResultText.text += "\n";
                if (responseObj.Exception == null)
                {
                    ResultText.text += "Got Response \n \n";

                    ResultText.text += string.Format("deleted objects \n");

                    responseObj.Response.DeletedObjects.ForEach((dObj) =>
                    {
                        ResultText.text += dObj.Key;
                    });
                }
                else
                {
                    ResultText.text += "Got Exception \n";
                }
            });
        }

        /*public void PostImage()
        {
            if (rawImage == null)
            {
                ResultText.text = "Please assign an image in the editor.";
                return;
            }

            Texture2D imageTexture = rawImage.texture as Texture2D;
            byte[] imageBytes = imageTexture.EncodeToPNG();

            using (var stream = new MemoryStream(imageBytes))
            {
                // Generate a unique file name using the current timestamp and a GUID
                string timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
                string uniqueId = Guid.NewGuid().ToString("N").Substring(0, 8);
                string fileName = $"image_{timestamp}_{uniqueId}.png";

                ResultText.text = "Creating request object";
                var request = new PostObjectRequest()
                {
                    Bucket = S3BucketName,
                    Key = fileName,
                    InputStream = stream,
                    CannedACL = S3CannedACL.Private
                };

                ResultText.text = "Uploading image...";
                Debug.Log(fileName);

                Client.PostObjectAsync(request, (responseObj) =>
                {
                    Debug.Log("trying");
                    if (responseObj.Exception == null)
                    {
                        Debug.Log("if");
                        ResultText.text = string.Format("Image {0} uploaded to bucket {1}", responseObj.Request.Key, responseObj.Request.Bucket);
                    }
                    else
                    {
                        Debug.Log("if2");
                        Debug.Log("error" + responseObj.Response.HttpStatusCode.ToString());
                        ResultText.text = "Error uploading image";
                        ResultText.text += string.Format("\nReceived error {0}", responseObj.Response.HttpStatusCode.ToString());
                    }
                    Debug.Log("fin trying");
                });
                Debug.Log("finishing");
            }
        }*/

        #region helper methods

        private string GetFileHelper()
        {
            var fileName = SampleFileName;

            if (!File.Exists(Application.persistentDataPath + Path.DirectorySeparatorChar + fileName))
            {
                var streamReader = File.CreateText(Application.persistentDataPath + Path.DirectorySeparatorChar + fileName);
                streamReader.WriteLine("This is a sample s3 file uploaded from unity s3 sample");
                streamReader.Close();
            }
            return fileName;
        }

        private string GetPostPolicy(string bucketName, string key, string contentType)
        {
            bucketName = bucketName.Trim();

            key = key.Trim();
            // uploadFileName cannot start with /
            if (!string.IsNullOrEmpty(key) && key[0] == '/')
            {
                throw new ArgumentException("uploadFileName cannot start with / ");
            }

            contentType = contentType.Trim();

            if (string.IsNullOrEmpty(bucketName))
            {
                throw new ArgumentException("bucketName cannot be null or empty. It's required to build post policy");
            }
            if (string.IsNullOrEmpty(key))
            {
                throw new ArgumentException("uploadFileName cannot be null or empty. It's required to build post policy");
            }
            if (string.IsNullOrEmpty(contentType))
            {
                throw new ArgumentException("contentType cannot be null or empty. It's required to build post policy");
            }

            string policyString = null;
            int position = key.LastIndexOf('/');
            if (position == -1)
            {
                policyString = "{\"expiration\": \"" + DateTime.UtcNow.AddHours(24).ToString("yyyy-MM-ddTHH:mm:ssZ") + "\",\"conditions\": [{\"bucket\": \"" +
                    bucketName + "\"},[\"starts-with\", \"$key\", \"" + "\"],{\"acl\": \"private\"},[\"eq\", \"$Content-Type\", " + "\"" + contentType + "\"" + "]]}";
            }
            else
            {
                policyString = "{\"expiration\": \"" + DateTime.UtcNow.AddHours(24).ToString("yyyy-MM-ddTHH:mm:ssZ") + "\",\"conditions\": [{\"bucket\": \"" +
                    bucketName + "\"},[\"starts-with\", \"$key\", \"" + key.Substring(0, position) + "/\"],{\"acl\": \"private\"},[\"eq\", \"$Content-Type\", " + "\"" + contentType + "\"" + "]]}";
            }

            return policyString;
        }

    }

        #endregion
}
