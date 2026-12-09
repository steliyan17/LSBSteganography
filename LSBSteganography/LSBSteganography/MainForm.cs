
using System;
using System.Drawing;
using System.Windows.Forms;

namespace LSBSteganography;

public class MainForm : Form
{
    private TextBox pathBox = new();
    private TextBox messageBox = new();
    private Label capacityLabel = new();
    private Bitmap? selectedImage;

    public MainForm()
    {
        Text = "LSB Steganography";
        Width = 600;
        Height = 430;
        StartPosition = FormStartPosition.CenterScreen;

        var layout = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(15),
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true
        };

        layout.Controls.Add(new Label
        {
            Text = "Изображение:",
            AutoSize = true
        });

        pathBox.Width = 500;
        pathBox.ReadOnly = true;
        layout.Controls.Add(pathBox);

        var chooseButton = new Button
        {
            Text = "Избери изображение",
            AutoSize = true
        };

        chooseButton.Click += ChooseImage;
        layout.Controls.Add(chooseButton);

        capacityLabel.Text = "Капацитет: -";
        capacityLabel.AutoSize = true;
        layout.Controls.Add(capacityLabel);

        layout.Controls.Add(new Label
        {
            Text = "Тайно съобщение:",
            AutoSize = true
        });

        messageBox.Multiline = true;
        messageBox.Width = 500;
        messageBox.Height = 150;
        messageBox.ScrollBars = ScrollBars.Vertical;
        layout.Controls.Add(messageBox);

        var embedButton = new Button
        {
            Text = "Вгради и запази",
            AutoSize = true
        };
        embedButton.Click += Embed;
        layout.Controls.Add(embedButton);

        var extractButton = new Button
        {
            Text = "Извлечи съобщение",
            AutoSize = true
        };
        extractButton.Click += Extract;
        layout.Controls.Add(extractButton);

        var clearButton = new Button
        {
            Text = "Изчисти",
            AutoSize = true
        };
        clearButton.Click += (_, _) => messageBox.Clear();
        layout.Controls.Add(clearButton);

        Controls.Add(layout);
    }

    private void ChooseImage(object? sender, EventArgs e)
    {
        using OpenFileDialog dialog = new()
        {
            Filter = "Изображения|*.png;*.bmp"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        selectedImage?.Dispose();
        selectedImage = new Bitmap(dialog.FileName);

        pathBox.Text = dialog.FileName;

        capacityLabel.Text =
            $"Капацитет: {LsbCodec.GetCapacityBytes(selectedImage)} байта";
    }

    private void Embed(object? sender, EventArgs e)
    {
        if (selectedImage == null)
        {
            MessageBox.Show("Първо изберете изображение!");
            return;
        }

        using Bitmap copy = new Bitmap(selectedImage);

        try
        {
            LsbCodec.EmbedMessage(copy, messageBox.Text);

            using SaveFileDialog dialog = new()
            {
                Filter = "PNG изображение|*.png|BMP изображение|*.bmp",
                FileName = "stego_image.png",
                DefaultExt = "png"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            copy.Save(dialog.FileName);

            MessageBox.Show(
                "Съобщението е скрито успешно!",
                "Успешен запис",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void ClearForm()
    {
        pathBox.Clear();
        messageBox.Clear();

        capacityLabel.Text = "Капацитет: -";

        selectedImage?.Dispose();
        selectedImage = null;
    }

    private void Extract(object? sender, EventArgs e)
    {
        if (selectedImage == null)
        {
            MessageBox.Show("Първо изберете изображение!");
            return;
        }

        try
        {
            messageBox.Text =
                LsbCodec.ExtractMessage(selectedImage);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            selectedImage?.Dispose();

        base.Dispose(disposing);
    }
}
