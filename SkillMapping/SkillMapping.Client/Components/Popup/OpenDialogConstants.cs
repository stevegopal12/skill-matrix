using SkillMapping.Shared.Enums;
using MudBlazor;

namespace SkillMapping.Client.Components.Popup
{
    public class OpenDialogConstants
    {
        #region Master Data
        public static DialogParameters Job_Error_DuplicateData(string content)
        {
            return new()
            {
                { "PopupType", "error" },
                { "Subject", "Duplicate Data" },
                { "Content", "This record ("+content+") already exists"},
                { "ButtonConfirmText", "OK" },
                { "ButtonConfirmStyle",  nameof(ButtonStyle.primary_filled) },

            };
        }

        public static DialogParameters MasterData_Error_DuplicateData(string content)
        {
            return new()
            {
                { "PopupType", "error" },
                { "Subject", "Duplicate Data" },
                { "Content", "This record ("+content+") already exists"},
                { "ButtonConfirmText", "OK" },
                { "ButtonConfirmStyle",  nameof(ButtonStyle.primary_filled) },

            };
        }

        public static DialogParameters Employee_Error_DuplicateData(string content)
        {
            return new()
            {
                { "PopupType", "error" },
                { "Subject", "Duplicate Data" },
                { "Content", "This employee ("+content+") already exists"},
                { "ButtonConfirmText", "OK" },
                { "ButtonConfirmStyle",  nameof(ButtonStyle.primary_filled) },

            };
        }
        #endregion

        public static DialogParameters ResendVerifyEmail = new()
        {
            { "PopupType", "success" },
            { "Subject", "Link sent!" },
            { "Content", "A new verification email link has been sent to your registered email" },
            { "ButtonCancelText", "OK" },
            { "ButtonCancelStyle",  nameof(ButtonStyle.primary_filled) },

        };

        public static DialogParameters SetPassword = new()
        {
            { "PopupType", "warning" },
            { "Subject", "Set Password" },
            { "Content", "A \"Create Password\" link has been sent to your email. Please check your inbox and follow the link to set your password." },
            { "ButtonCancelText", "OK" },
            { "ButtonCancelStyle",  nameof(ButtonStyle.primary_filled) },

        };
        
        public static DialogParameters ForgotPassword = new()
        {
            { "PopupType", "success" },
            { "Subject", "Link sent!" },
            { "Content", "A new create new password link has been sent to your registered email" },
            { "ButtonCancelText", "OK" },
            { "ButtonCancelStyle",  nameof(ButtonStyle.primary_filled) },

        };

        public static DialogParameters CreateSuccessful = new()
        {
            { "PopupType", "success" },
            { "Subject", "Success!" },
            { "Content", "Your data has been created." },
            { "ButtonCancelText", "OK" },
            { "ButtonCancelStyle",  nameof(ButtonStyle.primary_filled) },

        };

        public static DialogParameters UpdateSuccessful = new()
        {
            { "PopupType", "success" },
            { "Subject", "Success!" },
            { "Content", "Your data has been updated." },
            { "ButtonCancelText", "OK" },
            { "ButtonCancelStyle",  nameof(ButtonStyle.primary_filled) },

        };

        public static DialogParameters UpdateProfileSuccessful = new()
        {
            { "PopupType", "success" },
            { "Subject", "Success!" },
            { "Content", "Your profile has been updated." },
            { "ButtonCancelText", "OK" },
            { "ButtonCancelStyle",  nameof(ButtonStyle.primary_filled) },

        };

        public static DialogParameters UpdateFailure = new()
        {
            { "PopupType", "error" },
            { "Subject", "Error" },
            { "Content", "Your data not updated yet." },
            { "ButtonCancelText", "OK" },
            { "ButtonCancelStyle",  nameof(ButtonStyle.primary_filled) },

        };

        public static DialogParameters UnsavedChange = new()
        {
            { "PopupType", "error" },
            { "Subject", "Unsaved changes" },
            { "Content", "You have made some changes. Do you want to discard or cancel to continue the changes?" },
            { "ButtonConfirmText", "Discard" },
            { "ButtonConfirmStyle", nameof(ButtonStyle.primary_filled) },
            { "ButtonCancelText", "Continue" },
            { "ButtonCancelStyle",  nameof(ButtonStyle.primary_outlined) },
        };

    
        public static DialogParameters VesselUnsavedChange = new()
        {
            { "PopupType", "error" },
            { "Subject", "Unsaved record" },
            { "Content", "VesselUnsavedChangeContent" },
            { "ButtonConfirmText", "Discard" },
            { "ButtonConfirmStyle", nameof(ButtonStyle.primary_filled) },
            { "ButtonCancelText", "Continue" },
            { "ButtonCancelStyle",  nameof(ButtonStyle.primary_outlined) },
        };

        // Voyage Report Popup 
        /// <summary>
        ///  Page use _ Type Popup _ Popup Purpose  
        /// </summary>

        public static DialogParameters VoyageReport_Success_UploadAndValidate = new()
        {
                { "PopupType", "success" },
                { "Subject", "Success!" },
                { "Content", "Voyage Report data file has been validated.\r\nPlease proceed to dashboard to view your data." },
                { "ButtonConfirmText", "Go to Dashboard" },
                { "ButtonConfirmStyle",  nameof(ButtonStyle.primary_filled) },
        };
        public static DialogParameters VoyageReport_Success_UploadTemplateBySuperAdmin = new()
        {
                { "PopupType", "success" },
                { "Subject", "Success!" },
                { "Content", "Your template has been uploaded." },
                { "ButtonConfirmText", "OK" },
                { "ButtonConfirmStyle",  nameof(ButtonStyle.primary_filled) },
        };
        public static DialogParameters VoyageReport_Warning_DataOvewride= new()
        {
                { "PopupType", "warning" },
                { "Subject", "Data Overwrite!" },
                { "Content", "The file contains records for the same date and time \r\nfor the same vessel as existing in the system? Do you \r\nwant to overwrite?" },
                { "ButtonConfirmText", "Yes" },
                { "ButtonConfirmStyle", nameof(ButtonStyle.primary_filled) },
                { "ButtonCancelText", "Cancel" },
                { "ButtonCancelStyle",  nameof(ButtonStyle.primary_outlined) },
        };
        public static DialogParameters VoyageReport_Error_InvalidFormatSingleColumn(string columnName)
        {
            return new()
            {
                { "PopupType", "error" },
                { "Subject", "Invalid Format" },
                { "Content", columnName},
                { "ButtonConfirmText", "OK" },
                { "ButtonConfirmStyle",  nameof(ButtonStyle.primary_filled) },

            };
        }
        public static DialogParameters VoyageReport_Error_VesselNotExist= new()
        {
                { "PopupType", "error" },
                { "Subject", "Error" },
                { "Content", "The file contains vessel name that does not exist in \r\nthe database." },
                { "ButtonConfirmText", "OK" },
                { "ButtonConfirmStyle",  nameof(ButtonStyle.primary_filled) },
        };
        public static DialogParameters VoyageReport_Error_InvalidFormatMultipleColumn = new()
        {
                { "PopupType", "error" },
                { "Subject", "Invalid Format" },
                { "Content", "One or more columns have an invalid format" },
                { "ButtonConfirmText", "OK" },
                { "ButtonConfirmStyle",  nameof(ButtonStyle.primary_filled) },
        };
        public static DialogParameters VoyageReport_Error_Duplicate = new()
        {
                { "PopupType", "error" },
                { "Subject", "Duplicate Input" },
                { "Content", "More than one entry exists with the same vessel with \r\nthe same date and time" },
                { "ButtonConfirmText", "OK" },
                { "ButtonConfirmStyle",  nameof(ButtonStyle.primary_filled) },
             
        };
        public static DialogParameters VoyageReport_Error_MandatoryFields = new ()
        {
                { "PopupType", "error" },
                { "Subject", "Mandatory Fields" },
                { "Content", "Please fill all the mandatory fields" },
                { "ButtonConfirmText", "OK" },
                { "ButtonConfirmStyle",  nameof(ButtonStyle.primary_filled) },
                { "RedStar",  true },
        };
        public static DialogParameters VoyageReport_Warning_ExceedsFileLimit = new()
        {
                { "PopupType", "warning" },
                { "Subject", "Exceeds File Limit" },
                { "Content", "The attachment file size is over limit" },
                { "ButtonConfirmText", "Re-upload" },
                { "ButtonConfirmStyle",  nameof(ButtonStyle.primary_outlined) },
        };
        public static DialogParameters VoyageReport_Error_LeavingWithoutImport = new()
        {
                { "PopupType", "error" },
                { "Subject", "Important" },
                { "Content", "Leaving without importing the voyage report will \r\nprevent you from viewing your data on the CII \r\noverview dashboard. Are you sure?" },
                { "ButtonConfirmText", "Yes" },
                { "ButtonConfirmStyle", nameof(ButtonStyle.primary_filled) },
                { "ButtonCancelText", "Cancel" },
                { "ButtonCancelStyle",  nameof(ButtonStyle.primary_outlined) },
        };
        public static DialogParameters VoyageReport_Error_DeleteFile = new ()
        {
                { "PopupType", "error" },   
                { "Subject", "Delete File" },
                { "Content", "Do you want to delete this uploaded file?" },
                { "ButtonConfirmText", "Yes" },
                { "ButtonConfirmStyle", nameof(ButtonStyle.primary_filled) },
                { "ButtonCancelText", "No" },
                { "ButtonCancelStyle",  nameof(ButtonStyle.primary_outlined) },
        };
        public static DialogParameters VoyageReport_Error_InvalidFileType = new()
        {
                { "PopupType", "error" },
                { "Subject", "Invalid Format" },
                { "Content", "This file type is invalid." },
                { "ButtonConfirmText", "OK" },
                { "ButtonConfirmStyle",  nameof(ButtonStyle.primary_filled) },
        };

        // UDM

        public static DialogParameters UDM_Success_UpdateSuccessful = new()
        {
            { "PopupType", "success" },
            { "Subject", "Success!" },
            { "Content", "This user data has been updated." },
            { "ButtonCancelText", "OK" },
            { "ButtonCancelStyle",  nameof(ButtonStyle.primary_filled) },

        };

        public static DialogParameters UDM_Error_UnsaveChange = new()
        {
            { "PopupType", "error" },
            { "Subject", "Unsaved changes" },
            { "Content", "You have made some changes.\r\nDo you want to discard or save the changes? " },
            { "ButtonConfirmText", "Discard" },
            { "ButtonConfirmStyle", nameof(ButtonStyle.primary_filled) },
            { "ButtonCancelText", "Continue" },
            { "ButtonCancelStyle",  nameof(ButtonStyle.primary_outlined) },
        };
        // Company registration

        public static DialogParameters CR_Error_UnsaveChange = new()
        {
            { "PopupType", "error" },
            { "Subject", "Unsaved changes" },
            { "Content", "You have made some changes. Do you want to discard or cancel to continue the changes?" },
            { "ButtonConfirmText", "Discard" },
            { "ButtonConfirmStyle", nameof(ButtonStyle.primary_filled) },
            { "ButtonCancelText", "Cancel" },
            { "ButtonCancelStyle",  nameof(ButtonStyle.primary_outlined) },
        };
        // User login out handle popup

        public static DialogParameters User_Error_LogOut = new()
        {
            { "PopupType", "error" },
            { "Subject", "Log Out" },
            { "Content", "You’re about to log out\r\nAre you sure?" },
            { "ButtonConfirmText", "Logout" },
            { "ButtonConfirmStyle", nameof(ButtonStyle.primary_filled) },
            { "ButtonCancelText", "Cancel" },
            { "ButtonCancelStyle",  nameof(ButtonStyle.primary_outlined) },
        };
        public static DialogParameters DynamicUpdateSuccessful(string message, string subject = "Updated!", string ButtonCancelStyle = "OK")
        {
            return new()
            {
                { "PopupType", "success" },
                { "Subject", subject },
                { "Content", message },
                { "ButtonConfirmText", ButtonCancelStyle },
                { "ButtonConfirmStyle",  nameof(ButtonStyle.primary_filled) },

            };
        }

        public static DialogParameters DynamicUpdateFailure(string message, string subject = "Error", bool haveHTMLContent = false)
        {
            return new()
            {
                { "PopupType", "error" },
                { "Subject", subject },
                { "Content", message },
                { "ButtonConfirmText", "OK" },
                { "ButtonConfirmStyle",  nameof(ButtonStyle.primary_filled) },
                { "HaveHTMLContent",  haveHTMLContent },
            };
        }

        #region Tenant Management
        public static DialogParameters Tenant_Warning_ChangeStatus = new()
        {
            { "PopupType", "warning" },
            { "Subject", "Change status" },
            { "Content", "You’re about to change status of Tenant.\r\nAre you sure?" },
            { "ButtonConfirmText", "Yes" },
            { "ButtonConfirmStyle", nameof(ButtonStyle.primary_filled) },
            { "ButtonCancelText", "Cancel" },
            { "ButtonCancelStyle",  nameof(ButtonStyle.primary_outlined) },
        };
        #endregion

        public static DialogParameters UDM_ConfirmDelete(string message)
        {
            return new()
            {
                { "PopupType", "warning" },
                { "Subject", "Confirm Delete" },
                { "Content", message },
                { "ButtonConfirmText", "Delete" },
                { "ButtonConfirmStyle", nameof(ButtonStyle.primary_filled) },
                { "ButtonCancelText", "Cancel" },
                { "ButtonCancelStyle", nameof(ButtonStyle.primary_outlined) },
            };
        }

        public static DialogParameters UDM_ConfirmRestore(string message)
        {
            return new()
            {
                { "PopupType", "warning" },
                { "Subject", "Confirm Restore" },
                { "Content", message },
                { "ButtonConfirmText", "Restore" },
                { "ButtonConfirmStyle", nameof(ButtonStyle.primary_filled) },
                { "ButtonCancelText", "Cancel" },
                { "ButtonCancelStyle", nameof(ButtonStyle.primary_outlined) },
            };
        }
    }
}
