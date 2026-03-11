using InfoTrackAssignmentUI.Helpers;
using Microsoft.AspNetCore.Components;
using Radzen;
using Shared.Models;

namespace InfoTrackAssignmentUI.Pages
{
    public partial class Home
    {
        [Inject]
        public ScrapeMSHelper _scrapeMSHelper { get; set; }

        [Inject]
        public NotificationService _notificationService { get; set; }

        public List<Solicitor> solicitors = new List<Solicitor>();

        public bool isLoading;

        public bool isTableLoading;

        public bool isEmpty => !isLoading && solicitors.Count == 0;

        public bool IsError;

        public bool refreshData;

        public string selectedCounty = Constants.Countries[0];

        public string ErrorDescription;

        protected override void OnInitialized()
        {
            base.OnInitialized();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                isTableLoading = true;

                StateHasChanged();

                await GetSolicitors();

                isTableLoading = false;

                StateHasChanged();
            }

            await base.OnAfterRenderAsync(firstRender);
        }

        public async Task GetSolicitors()
        {
            isTableLoading = true;

            StateHasChanged();
            // This is just to test the connection between the UI and the Scrape MS, we could also move this to a button click or something like that
            var solicitorsResponse = await _scrapeMSHelper.GetSolicitorsByCountyAsync(selectedCounty, refreshData);

            if (solicitorsResponse.IsError)
            {
                IsError = true;
                ErrorDescription = solicitorsResponse.ErrorMessage;

                var message = new NotificationMessage { Severity = NotificationSeverity.Error, Summary = "Error Occured", Detail = ErrorDescription, Duration = 4000 };

                _notificationService.Notify(message);

                StateHasChanged();

                return;
            }

            if (solicitorsResponse.dto.Any())
            {
                solicitors = solicitorsResponse.dto;
            }

            isTableLoading = false;

            StateHasChanged();
        }

        public async Task OnCountyChanged(object value)
        {
            selectedCounty = value?.ToString();

            isTableLoading = true;

            await GetSolicitors();

            isTableLoading = false;
        }

        public void OnRefreshChanged(bool value)
        {
            refreshData = value;
        }
    }
}
