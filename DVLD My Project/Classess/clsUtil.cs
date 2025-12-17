using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_My_Project
{
    public class clsUtil
    {
        public static string GenerateGuid()
        {
            Guid guid = Guid.NewGuid();
            return guid.ToString();
        }

        public static bool CreateFolderIFDoesntExist(string FilePath)
        {
            if (!Directory.Exists(FilePath))
            {
                try
                {
                    Directory.CreateDirectory(FilePath);
                    return true;
                }
                catch(Exception ex) 
                {
                    MessageBox.Show("Error Creating Folder", ex.Message);
                    return false;
                }
              
            }
            return true;
        }

        public static string ReplaceFileNameWithGuid(string SourceFile)
        {
            string FileName = SourceFile;
            FileInfo Fi = new FileInfo(FileName);
            string Extn= Fi.Extension;
            return GenerateGuid() + Extn;
        }

        public static bool CopyImageToProjectFolder(ref string SourceFile)
        {
            string DestinationFolder = @"C:\DVLD-People-Images\";
            if (!CreateFolderIFDoesntExist(DestinationFolder))
            {
                return false;
            }
            string destinationfile = DestinationFolder + ReplaceFileNameWithGuid(SourceFile);
            try
            {
                File.Copy(SourceFile, destinationfile, true);
            }

            catch (IOException iox)
            {
                MessageBox.Show(iox.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            SourceFile= destinationfile;
            return true;

        }



    }
}
