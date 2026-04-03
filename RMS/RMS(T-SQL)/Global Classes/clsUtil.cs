using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MessageBox = System.Windows.Forms.MessageBox;


namespace RMS_T_SQL_.Global_Classes
{
    public class clsUtil
    {
        public static Guid GenerateGUID()
        {
            return Guid.NewGuid();
        }
        public static bool CreateFolderIfDoesNotExist(string FolderPath)
        {
            if (!Directory.Exists(FolderPath))
            {

                try
                {
                    Directory.CreateDirectory(FolderPath);
                    return true;

                }

                catch (Exception ex)
                {

                    MessageBox.Show("Error creating folder: " + ex.Message);
                    return false;

                }

            }
            else { 
            
                return true;
            }
            
        }

        public static string ReplaceFileNameWithGUID(string sourceFile)
        {
            string fileName = sourceFile;
            FileInfo fi = new FileInfo(fileName);
            string extn = fi.Extension;
            return GenerateGUID() + extn;

        }

        public static bool CopyImageToProjectImagesFolder(ref string sourceFile)
        {
         string DestinationFolder = @"C:\RMS-People-Images\";

            if (!CreateFolderIfDoesNotExist(DestinationFolder))
                return false;

            string destinationFile = DestinationFolder + ReplaceFileNameWithGUID(sourceFile);

            try
            {

                File.Copy(sourceFile, destinationFile, true);
            }
            catch (IOException iox)
            {

                MessageBox.Show(iox.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            sourceFile = destinationFile;
            return true;

        }

    }
}
