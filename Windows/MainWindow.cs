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

           Panel tabPanel = new Panel();

           tabPanel.Dock = DockStyle.Top;
           tabPanel.Height = 40;
           tabPanel.BackColor = ColorTranslator.FromHtml("#29183E"); 

           Panel navPanel = new Panel();

           navPanel.Dock = DockStyle.Top;
           navPanel.Height = 48;
           navPanel.BackColor = ColorTranslator.FromHtml("#3D2856");

            Panel contentPanel = new Panel();

            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = ColorTranslator.FromHtml("#100D19");

            Button backButton = new Button();

            backButton.Text = "←";
            backButton.Width = 40;
            backButton.Height = 32;
            backButton.Location = new Point(8,8);
            backButton.FlatStyle = FlatStyle.Flat;

            Button fowardButton = new Button();

            fowardButton.Text = "→";
            fowardButton.Width = 40;
            fowardButton.Height = 32;
            fowardButton.Location = new Point(56, 8);
            fowardButton.FlatStyle = FlatStyle.Flat;

            Button reloadButton = new Button();

            reloadButton.Text = "↻";
            reloadButton.Width = 40;
            reloadButton.Height = 32;
            reloadButton.Location = new Point(104, 8);
            reloadButton.FlatStyle = FlatStyle.Flat; 

            Button homeButton = new Button();

            homeButton.Text = "⌂";
            homeButton.Width = 40;
            homeButton.Height = 32;
            homeButton.Location = new Point(152, 8);
            homeButton.FlatStyle = FlatStyle.Flat; 

            TextBox addressBar = new TextBox();

            addressBar.Location = new Point(200, 10);
            addressBar.Width = 850;
            addressBar.Font = new Font("Segoe UI", 12);
            addressBar.PlaceholderText = "Search or enter a URL";
            addressBar.BackColor = ColorTranslator.FromHtml("#100D19");
            addressBar.ForeColor = ColorTranslator.FromHtml("#EEE4FF");
            addressBar.BorderStyle = BorderStyle.FixedSingle;
            
            addressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            Button firstTab = new Button();

            firstTab.Text = "New Tab";
            firstTab.Width = 180;
            firstTab.Height = 32;
            firstTab.Location = new Point(8, 4);
            firstTab.FlatStyle = FlatStyle.Flat;
            firstTab.BackColor = ColorTranslator.FromHtml("#3D2856");
            firstTab.ForeColor = ColorTranslator.FromHtml("#EEE4FF");

            Button newTab = new Button();

            newTab.Text = "+";
            newTab.Width = 32;
            newTab.Height = 32;
            newTab.Location = new Point(196, 4);
            newTab.FlatStyle = FlatStyle.Flat;
            newTab.BackColor = ColorTranslator.FromHtml("#29183E");
            newTab.ForeColor = ColorTranslator.FromHtml("#EEE4FF");



            Controls.Add(contentPanel);
            Controls.Add(navPanel);
            Controls.Add(tabPanel);
            navPanel.Controls.Add(backButton);
            navPanel.Controls.Add(fowardButton);
            navPanel.Controls.Add(reloadButton);
            navPanel.Controls.Add(homeButton);
            navPanel.Controls.Add(addressBar);
            tabPanel.Controls.Add(firstTab);
            tabPanel.Controls.Add(newTab);

        }
    }
}