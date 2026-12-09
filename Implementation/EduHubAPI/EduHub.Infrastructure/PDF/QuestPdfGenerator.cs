
using EduHub.Application.Abstractions;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EduHub.Infrastructure.PDF
{
    /// <summary>
    /// Generates PDF certificates for completed courses.
    /// </summary>
    public class QuestPdfGenerator : IPdfGenerator
    {
        /// <summary>
        /// Generates a completion certificate as a PDF document.
        /// </summary>
        /// <param name="studentName">The name of the student receiving the certificate.</param>
        /// <param name="courseTitle">The title of the completed course.</param>
        /// <param name="issueDate">The date on which the certificate was issued.</param>
        /// <param name="certificateNumber">The certificate verification number.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>A task containing the generated PDF bytes.</returns>
        public Task<byte[]> GenerateCertificateAsync(
            string studentName,
            string courseTitle,
            DateTime issueDate,
            string certificateNumber,
            CancellationToken ct = default)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(40);
                    page.PageColor(Colors.White);

                    page.Content()
                        .Border(5)
                        .BorderColor(Colors.Blue.Darken2)
                        .Padding(30)
                        .Column(column =>
                        {
                            column.Spacing(20);

                            column.Item()
                                .AlignCenter()
                                .Text("EDUHUB")
                                .FontSize(22)
                                .Bold()
                                .FontColor(Colors.Blue.Darken2);

                            column.Item()
                                .AlignCenter()
                                .Text("CERTIFICATE OF COMPLETION")
                                .FontSize(30)
                                .Bold();

                            column.Item()
                                .AlignCenter()
                                .Text("This certificate is proudly presented to")
                                .FontSize(16);

                            column.Item()
                                .AlignCenter()
                                .Text(studentName)
                                .FontSize(28)
                                .Bold()
                                .FontColor(Colors.Blue.Darken2);

                            column.Item()
                                .AlignCenter()
                                .Text("For successfully completing the course")
                                .FontSize(16);

                            column.Item()
                                .AlignCenter()
                                .Text(courseTitle)
                                .FontSize(23)
                                .Bold();

                            column.Item()
                                .AlignCenter()
                                .Text($"Issue Date: {issueDate:yyyy-MM-dd}")
                                .FontSize(14);

                            column.Item()
                                .AlignCenter()
                                .Text($"Verification Code: {certificateNumber}")
                                .FontSize(12);
                        });
                });
            }).GeneratePdf();

            return Task.FromResult(pdf);
        }
    }
}
