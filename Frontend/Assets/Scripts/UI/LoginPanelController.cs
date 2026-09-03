using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ThreeDEducation.Core;
using ThreeDEducation.Services;

namespace ThreeDEducation.UI
{
    /// <summary>Экран входа (раздел 88 ТЗ): email/password → AuthService.LoginAsync → AppState.CurrentUser.</summary>
    public class LoginPanelController : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TMP_InputField emailInput;
        [SerializeField] private TMP_InputField passwordInput;
        [SerializeField] private TMP_Text errorText;
        [SerializeField] private Button loginButton;
        [SerializeField] private GameObject loggedInRoot;
        [SerializeField] private TMP_Text loggedInLabel;
        [SerializeField] private Button logoutButton;

        private IAuthService _authService;

        public event Action LoggedIn;

        public void Initialize(IAuthService authService)
        {
            _authService = authService;

            if (loginButton != null) loginButton.onClick.AddListener(OnLoginClicked);
            if (logoutButton != null) logoutButton.onClick.AddListener(OnLogoutClicked);

            if (_authService.IsLoggedIn)
            {
                ShowLoggedIn();
            }
        }

        private async void OnLoginClicked()
        {
            SetError(string.Empty);

            var email = emailInput != null ? emailInput.text : string.Empty;
            var password = passwordInput != null ? passwordInput.text : string.Empty;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                SetError("Введите email и пароль");
                return;
            }

            try
            {
                await _authService.LoginAsync(email, password);
                ShowLoggedIn();
                LoggedIn?.Invoke();
            }
            catch (Exception)
            {
                SetError("Неверный email или пароль");
            }
        }

        private async void OnLogoutClicked()
        {
            await _authService.LogoutAsync();
            AppState.Instance.CurrentUser = null;

            if (panelRoot != null) panelRoot.SetActive(true);
            if (loggedInRoot != null) loggedInRoot.SetActive(false);
        }

        private void ShowLoggedIn()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            if (loggedInRoot != null) loggedInRoot.SetActive(true);
            if (loggedInLabel != null && emailInput != null) loggedInLabel.text = emailInput.text;
        }

        private void SetError(string message)
        {
            if (errorText != null) errorText.text = message;
        }
    }
}
