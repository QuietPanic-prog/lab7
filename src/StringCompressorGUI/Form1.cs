using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Module.Core;
using StringCompressorGUI.Services;

namespace StringCompressorGUI;

/// <summary>
/// Interaction logic for Form1. Handles compression UI events and delegates to ArchiveProcessor.
/// </summary>
public partial class Form1 : Form
{
    private readonly IStringCompressor _compressor;
    private readonly ArchiveProcessor _archiveProcessor;

    public Form1()
    {
        InitializeComponent();
        
        // Инициализируем SUT, используя лучшую реализацию по итогам тестирования (Версия 2)
        _compressor = new StringCompressor();
        _archiveProcessor = new ArchiveProcessor(_compressor);

        RefreshArchiveUI();
    }

    private void btnQuickCompress_Click(object sender, EventArgs e)
    {
        try
        {
            string input = txtQuickInput.Text;
            if (input == null) throw new ArgumentNullException(nameof(input));

            string result = _compressor.Compress(input);
            txtQuickOutput.Text = result;

            int inputLen = input.Length;
            int outputLen = result.Length;
            double ratio = inputLen == 0 ? 0.0 : (double)outputLen / inputLen;

            lblQuickStats.Text = $"Исходная длина: {inputLen} | Сжатая длина: {outputLen} | Коэффициент сжатия: {ratio:P2}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка сжатия", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnQuickDecompress_Click(object sender, EventArgs e)
    {
        try
        {
            string input = txtQuickInput.Text;
            if (input == null) throw new ArgumentNullException(nameof(input));

            string result = _compressor.Decompress(input);
            txtQuickOutput.Text = result;

            int inputLen = input.Length;
            int outputLen = result.Length;
            double ratio = outputLen == 0 ? 0.0 : (double)inputLen / outputLen;

            lblQuickStats.Text = $"Сжатая длина (вход): {inputLen} | Распакованная длина: {outputLen} | Коэффициент расширения: {ratio:P2}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка распаковки", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDocAdd_Click(object sender, EventArgs e)
    {
        try
        {
            string name = txtDocName.Text;
            string content = txtDocContent.Text;

            _archiveProcessor.AddDocument(name, content);
            
            txtDocName.Clear();
            txtDocContent.Clear();
            RefreshArchiveUI();
            
            MessageBox.Show($"Документ '{name}' успешно добавлен в архив.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка добавления документа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnDocExtract_Click(object sender, EventArgs e)
    {
        try
        {
            if (lstArchiveDocs.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите документ из списка.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Извлекаем имя документа из строки списка "name (compressedSize символов)"
            string selectedItem = lstArchiveDocs.SelectedItem.ToString();
            string name = selectedItem.Substring(0, selectedItem.LastIndexOf(" ("));

            string content = _archiveProcessor.ExtractDocument(name);
            txtDocExtracted.Text = content;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка извлечения документа", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDocRemove_Click(object sender, EventArgs e)
    {
        try
        {
            if (lstArchiveDocs.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите документ из списка.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedItem = lstArchiveDocs.SelectedItem.ToString();
            string name = selectedItem.Substring(0, selectedItem.LastIndexOf(" ("));

            _archiveProcessor.RemoveDocument(name);
            txtDocExtracted.Clear();
            RefreshArchiveUI();
            
            MessageBox.Show($"Документ '{name}' успешно удален из архива.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка удаления документа", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshArchiveUI()
    {
        lstArchiveDocs.Items.Clear();
        var stats = _archiveProcessor.GetDocumentStats();
        foreach (var kvp in stats)
        {
            lstArchiveDocs.Items.Add($"{kvp.Key} ({kvp.Value} символов)");
        }

        lblArchiveStats.Text = $"Документов в архиве: {_archiveProcessor.DocumentCount}\n" +
                               $"Средний коэф. сжатия: {_archiveProcessor.GetAverageCompressionRatio():P2}";
    }
}
