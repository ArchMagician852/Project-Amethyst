
using Microsoft.Web.WebView2.WinForms;

namespace Amethyst.Windows
{
    class MainWindow : Form
    {

        public MainWindow()
        {
            Text = "Amethyst";
            Width = 1280;
            Height = 720;

            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(800, 450);
            BackColor = ColorTranslator.FromHtml("#100D19");
            ForeColor = ColorTranslator.FromHtml("#EEE4FF");

            // Tab panel
            Panel tabPanel = new Panel();

            tabPanel.Dock = DockStyle.Top;
            tabPanel.Height = 40;
            tabPanel.BackColor = ColorTranslator.FromHtml("#29183E");

            // Navigation panel
            Panel navPanel = new Panel();

            navPanel.Dock = DockStyle.Top;
            navPanel.Height = 48;
            navPanel.BackColor = ColorTranslator.FromHtml("#3D2856");

            // Browser content panel
            Panel contentPanel = new Panel();

            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = ColorTranslator.FromHtml("#100D19");

            // Back button
            Button backButton = new Button();

            backButton.Text = "←";
            backButton.Width = 40;
            backButton.Height = 32;
            backButton.Location = new Point(8, 8);
            backButton.FlatStyle = FlatStyle.Flat;

            // Forward button
            Button forwardButton = new Button();

            forwardButton.Text = "→";
            forwardButton.Width = 40;
            forwardButton.Height = 32;
            forwardButton.Location = new Point(56, 8);
            forwardButton.FlatStyle = FlatStyle.Flat;

            // Reload button
            Button reloadButton = new Button();

            reloadButton.Text = "↻";
            reloadButton.Width = 40;
            reloadButton.Height = 32;
            reloadButton.Location = new Point(104, 8);
            reloadButton.FlatStyle = FlatStyle.Flat;

            // Home button
            Button homeButton = new Button();

            homeButton.Text = "⌂";
            homeButton.Width = 40;
            homeButton.Height = 32;
            homeButton.Location = new Point(152, 8);
            homeButton.FlatStyle = FlatStyle.Flat;

            // Address bar container
            Panel addressContainer = new Panel();

            addressContainer.Location = new Point(200, 10);
            addressContainer.Width = 850;
            addressContainer.Height = 28;
            addressContainer.BackColor = ColorTranslator.FromHtml("#100D19");
            addressContainer.BorderStyle = BorderStyle.FixedSingle;
            addressContainer.Anchor = AnchorStyles.Top |
                                    AnchorStyles.Left |
                                    AnchorStyles.Right;

            // Address bar
            TextBox addressBar = new TextBox();

            addressContainer.Location = new Point(200, 8);
            addressContainer.Height = 32;
            addressBar.Font = new Font("Segoe UI", 12);
            addressBar.PlaceholderText = "Search or enter a URL";
            addressBar.BackColor = ColorTranslator.FromHtml("#100D19");
            addressBar.ForeColor = ColorTranslator.FromHtml("#EEE4FF");
            addressBar.BorderStyle = BorderStyle.None;
            addressBar.Location = new Point(
                10,
                (addressContainer.ClientSize.Height - addressBar.Height) / 2
            );
            addressBar.Anchor = AnchorStyles.Top |
                                AnchorStyles.Left |
                                AnchorStyles.Right;

            addressContainer.Controls.Add(addressBar);
            addressBar.Width = addressContainer.ClientSize.Width - 20;


            // First browser tab
            Button firstTab = new Button();

            firstTab.Text = "New Tab";
            firstTab.Width = 180;
            firstTab.Height = 32;
            firstTab.Location = new Point(8, 4);
            firstTab.FlatStyle = FlatStyle.Flat;
            firstTab.BackColor = ColorTranslator.FromHtml("#3D2856");
            firstTab.ForeColor = ColorTranslator.FromHtml("#EEE4FF");

            // New tab button
            Button newTab = new Button();

            newTab.Text = "+";
            newTab.Width = 32;
            newTab.Height = 32;
            newTab.Location = new Point(196, 4);
            newTab.FlatStyle = FlatStyle.Flat;
            newTab.BackColor = ColorTranslator.FromHtml("#29183E");
            newTab.ForeColor = ColorTranslator.FromHtml("#EEE4FF");

            // WebView2 browser control
            WebView2 browserViewer = new WebView2();

            browserViewer.Dock = DockStyle.Fill;

            // Add browser to content panel
            contentPanel.Controls.Add(browserViewer);

            // Add panels to main window
            Controls.Add(contentPanel);
            Controls.Add(navPanel);
            Controls.Add(tabPanel);

            // Add navigation controls
            navPanel.Controls.Add(backButton);
            navPanel.Controls.Add(forwardButton);
            navPanel.Controls.Add(reloadButton);
            navPanel.Controls.Add(homeButton);
            navPanel.Controls.Add(addressContainer);

            // Add tab controls
            tabPanel.Controls.Add(firstTab);
            tabPanel.Controls.Add(newTab);
        }
    }
}
