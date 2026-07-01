using ClosedXML.Excel;
using EnglishLearning.Model;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace EnglishLearning.Services
{
    public static class ExcelQuestionImporter
    {
        public static List<Question> ReadQuestionsFromExcel (string filePath)
        {
            var questions = new List<Question>( );

            using ( var workbook = new XLWorkbook(filePath) )
            {
                var worksheet = workbook.Worksheet(1);
                var usedRange = worksheet.RangeUsed( );

                if ( usedRange == null )
                    throw new Exception("File Excel không có dữ liệu");

                int lastRow = usedRange.LastRow( ).RowNumber( );

                // Bắt đầu từ dòng 2 vì dòng 1 là header
                for ( int row = 2; row <= lastRow; row++ )
                {
                    string content = GetCellValue(worksheet, row, 1);
                    string answerA = GetCellValue(worksheet, row, 2);
                    string answerB = GetCellValue(worksheet, row, 3);
                    string answerC = GetCellValue(worksheet, row, 4);
                    string answerD = GetCellValue(worksheet, row, 5);
                    string correctAnswer = GetCellValue(worksheet, row, 6).ToUpper( );
                    string CreatedDateText = GetCellValue(worksheet, row, 7);

                    // Bỏ qua dòng trống hoàn toàn
                    if ( string.IsNullOrWhiteSpace(content) &&
                        string.IsNullOrWhiteSpace(answerA) &&
                        string.IsNullOrWhiteSpace(answerB) &&
                        string.IsNullOrWhiteSpace(answerC) &&
                        string.IsNullOrWhiteSpace(answerD) &&
                        string.IsNullOrWhiteSpace(correctAnswer) &&
                        string.IsNullOrWhiteSpace(CreatedDateText) )
                    {
                        continue;
                    }

                    if ( string.IsNullOrWhiteSpace(content) )
                        throw new Exception("Dòng " + row + ": Nội dung câu hỏi không được để trống");

                    if ( string.IsNullOrWhiteSpace(answerA) ||
                        string.IsNullOrWhiteSpace(answerB) ||
                        string.IsNullOrWhiteSpace(answerC) ||
                        string.IsNullOrWhiteSpace(answerD) )
                    {
                        throw new Exception("Dòng " + row + ": Vui lòng nhập đủ 4 đáp án");
                    }

                    if ( correctAnswer != "A" &&
                        correctAnswer != "B" &&
                        correctAnswer != "C" &&
                        correctAnswer != "D" )
                    {
                        throw new Exception("Dòng " + row + ": CorrectAnswer chỉ được là A, B, C hoặc D");
                    }

                    DateTime CreatedDate;
                    if ( !TryParseDate(CreatedDateText, out CreatedDate) )
                    {
                        throw new Exception("Dòng " + row + ": CreatedDate không hợp lệ. Nên nhập dạng yyyy-MM-dd, ví dụ 2026-07-01");
                    }

                    questions.Add(new Question
                    {
                        Content = NormalizeString(content),
                        AnswerA = NormalizeString(answerA),
                        AnswerB = NormalizeString(answerB),
                        AnswerC = NormalizeString(answerC),
                        AnswerD = NormalizeString(answerD),
                        CorrectAnswer = correctAnswer,
                        CreatedDate = CreatedDate.Date
                    });
                }
            }

            return questions;
        }

        private static string GetCellValue (IXLWorksheet worksheet, int row, int column)
        {
            return worksheet.Cell(row, column).GetFormattedString( ).Trim( );
        }

        private static bool TryParseDate (string input, out DateTime date)
        {
            return DateTime.TryParseExact(
                       input,
                       "yyyy-MM-dd",
                       CultureInfo.InvariantCulture,
                       DateTimeStyles.None,
                       out date)
                   ||
                   DateTime.TryParse(input, out date);
        }

        private static string NormalizeString (string content)
        {
            if ( string.IsNullOrWhiteSpace(content) )
                return string.Empty;

            content = content.Trim( );

            return char.ToUpper(content[0]) + content.Substring(1);
        }
    }
}
