using SkillMapping.Client.Components.Popup;
using SkillMapping.Client.Helper;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using MudBlazor;
using System.Linq.Expressions;

namespace SkillMapping.Client.Pages
{
    public class PageBase : ComponentBase, IDisposable
    {
        [Inject]
        protected IDialogService DialogService { get; set; }

        [Inject]
        protected IJSRuntime JSRuntime { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Inject]
        public AuthenticationStateProvider AuthProvider { get; set; }


        public virtual EditContext? editContext { get; set; }

        public virtual ValidationMessageStore? messageStore { get; set; }

        public virtual string Title { get { return ""; } }

        public virtual bool isFailure { get; set; }

        protected override async Task OnInitializedAsync()
        {
           
            await base.OnInitializedAsync();
        }

        protected override void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                try
                {
                   
                    InvokeAsync(async () =>
                    {
                        await JSRuntime.InvokeVoidAsync("windowResize");
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        public Func<T, object> GetSortExpression<T>(string column)
        {
            var property = typeof(T).GetProperty(column);
            if (property != null)
            {
                return x => property.GetValue(x) ?? "";
            }
            return x => "";
        }

        /// <summary>
        /// Check the input has error or not to update on UI
        /// Ex: 
        /// RoleDTO Input;
        /// CheckNameFieldStatus(Input, "RoleName", Input.RoleName)
        /// </summary>
        /// <param name="modelInput">DTO Input</param>
        /// <param name="fieldName">the field name want to check</param>
        /// <param name="inputValue">the field's value</param>
        /// <returns></returns>
        public bool CheckNameFieldStatus(object modelInput, string fieldName, string? inputValue)
        {
            var fieldIdentifier = new FieldIdentifier(modelInput, fieldName);

            if (editContext == null) return false;
            bool success = editContext!.Validate();

            // Using IsValid() to check for validation messages
            //bool isValid = editContext.IsValid(fieldIdentifier);
            var isValid = !editContext.GetValidationMessages(fieldIdentifier).Any();
            if ((!success || string.IsNullOrEmpty(inputValue)) && !isValid)
                return true;
            return false;
        }

        /// <summary>
        /// Validate the form is valid or invalid before call API
        /// Ex:
        /// private void OnInValidSubmit(EditContext editContext)
	    /// {
	    ///     OnInValidSubmit(editContext, typeof(RoleDTO), Input);
	    /// }
        /// </summary>
        /// <param name="context"></param>
        /// <param name="getTypeDTO"></param>
        /// <param name="modelInput"></param>
        public void OnInValidSubmit(EditContext context, Type getTypeDTO, object modelInput)
        {
            if (!context.Validate())
            {
                editContext = context;

                foreach (var property in getTypeDTO.GetProperties())
                {
                    //PropertyInfo? propInfo = getTypeDTO.GetProperty(property.Name);
                    var inputValue = property.GetValue(modelInput)?.ToString();

                    CheckNameFieldStatus(modelInput, property.Name, inputValue);
                }
            }
        }

        /// <summary>
        /// Set error message for a field data has type string
        /// </summary>
        /// <param name="accessor"></param>
        /// <param name="errMessage"></param>
        public void SetCustomError(Expression<Func<string>> accessor, string errMessage)
        {
            isFailure = true;
            var fieldIdentifier = FieldIdentifier.Create(accessor);
            messageStore?.Add(fieldIdentifier, errMessage);
            editContext?.NotifyValidationStateChanged(); // Force UI to update
        }
        /// <summary>
        /// Set error message for a field data has type integer
        /// </summary>
        /// <param name="accessor"></param>
        /// <param name="errMessage"></param>
        public void SetCustomError(Expression<Func<int?>> accessor, string errMessage)
        {
            isFailure = true;
            var fieldIdentifier = FieldIdentifier.Create(accessor);
            messageStore?.Add(fieldIdentifier, errMessage);
            editContext?.NotifyValidationStateChanged(); // Force UI to update
        }
        /// <summary>
        /// Clear all error message
        /// </summary>
        public void ClearCustomError()
        {
            isFailure = false;
            // Clear errors on successful submission
            messageStore?.Clear();
            editContext?.NotifyValidationStateChanged();
        }
        /// <summary>
        /// Clear error message for a special field only
        /// </summary>
        /// <param name="modelInput"></param>
        /// <param name="fieldName"></param>
        public void ClearFieldError(object modelInput, string fieldName)
        {
            var fieldIdentifier = new FieldIdentifier(modelInput, fieldName);
            messageStore?.Clear(fieldIdentifier);
            editContext?.NotifyValidationStateChanged(); // Force UI to update
        }
        public void NotifyFieldChanged(object modelInput, string fieldName)
        {
            if (editContext == null || modelInput == null) return;

            var fieldIdentifier = new FieldIdentifier(modelInput, fieldName);
            editContext.NotifyFieldChanged(fieldIdentifier);
        }
        public void HandleFieldChange<T>(
                        string action,
                        T input,
                        T initialSnapshot,
                        EditContext editContext,
                        string propertyName)
        {
            if (action.Contains("Edit"))
            {
                var prop = typeof(T).GetProperty(propertyName);
                if (prop != null)
                {
                    var currentValue = prop.GetValue(input);
                    var originalValue = prop.GetValue(initialSnapshot);

                    if (!Equals(currentValue, originalValue))
                    {
                        NotifyFieldChanged(input, propertyName);
                    }
                }
                //bool result = Shared.Utilities.Helper.AreEqual<T>(input, initialSnapshot);
                //if (!result)
                //{
                //    NotifyFieldChanged(input, propertyName);
                //}
            }
            else
            {
                NotifyFieldChanged(input, propertyName);
            }
        }
        public void HandleTextChanged<T>(
                                T input,
                                string fieldName,
                                string? value,
                                T initialSnapshot,
                                EditContext editContext,
                                string action,
                                Action<bool> onSaveEnabledChanged,
                                Action<bool> onHasUnsavedChangesChanged)
        {

            ClearFieldError(input, fieldName);
            HandleFieldChange(action, input, initialSnapshot, editContext, fieldName);
            // Validate field and form
            var errorProp = typeof(T).GetProperty(fieldName + "Error");
            bool success = !string.IsNullOrEmpty(value);
            var check = editContext.Validate();


            onSaveEnabledChanged(success && check);

            if (errorProp != null && errorProp.PropertyType == typeof(bool))
            {
                var status = CheckNameFieldStatus(input!, fieldName, value);
                errorProp.SetValue(input, status);
            }

            onHasUnsavedChangesChanged(editContext.IsModified());
        }

        public async Task<DialogResult?> OpenDialogConfirmAsync(DialogParameters parameters)
        {
            var options = new DialogOptions { CloseOnEscapeKey = true, BackdropClick = false };

            var dialog = DialogService.Show<StatusPopup>("", parameters, options);
            return await dialog?.Result!;
        }

        public async Task<DialogResult?> OpenDialogCustomColumn(List<HeaderColumnItem> originColumns, Action<List<HeaderColumnItem>> OnColumnUpdate)
        {
            var options = new DialogOptions { CloseOnEscapeKey = true, BackdropClick = false };
            var parameters = new DialogParameters<DialogCustomColumn>
            {
                { x => x.originColumns, originColumns },
                { x => x.OnColumnUpdate, OnColumnUpdate },
            };
            var dialog = DialogService.Show<DialogCustomColumn>("", parameters, options);
            return await dialog?.Result!;
        }
        public string GetPublicUrl(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath)) return string.Empty;

       
            var relativePath = filePath.Replace("wwwroot", "", StringComparison.OrdinalIgnoreCase)
                                       .Replace("\\", "/"); 
            if (!relativePath.StartsWith("/"))
                relativePath = "/" + relativePath;

            return relativePath;
        }

        public void NavigateUrl(string path)
        {
            NavigationManager.NavigateTo(path, true);
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
