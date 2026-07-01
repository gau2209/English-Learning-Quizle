using Dapper;
using EnglishLearning.Database;
using EnglishLearning.Helper;
using EnglishLearning.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnglishLearning.Repositories
{
    internal class QuestionRepository
    {
        public void Add (Question question)
        {
            using ( var connection = DatabaseHelper.GetConnection( ) )
            {
                connection.Open( );

                string sql = @"
                    INSERT INTO Questions
                    (
                        Content,
                        AnswerA,
                        AnswerB,
                        AnswerC,
                        AnswerD,
                        CorrectAnswer,
                        CreatedDate
                    )
                    VALUES
                    (
                        @Content,
                        @AnswerA,
                        @AnswerB,
                        @AnswerC,
                        @AnswerD,
                        @CorrectAnswer,
                        @CreatedDate
                    );
                ";

                using ( var command = new SqlCommand(sql, connection) )
                {
                    command.Parameters.AddWithValue("@Content", question.Content);
                    command.Parameters.AddWithValue("@AnswerA", question.AnswerA);
                    command.Parameters.AddWithValue("@AnswerB", question.AnswerB);
                    command.Parameters.AddWithValue("@AnswerC", question.AnswerC);
                    command.Parameters.AddWithValue("@AnswerD", question.AnswerD);
                    command.Parameters.AddWithValue("@CorrectAnswer", question.CorrectAnswer);
                    command.Parameters.AddWithValue("@CreatedDate", question.CreatedDate.Date);

                    command.ExecuteNonQuery( );
                }
            }
        }

        public string Add2(List<QuestionDTO> question)
        {

            using ( var connection = DatabaseHelper.GetConnection( ) )
            {
                connection.Open( );

                var param = new DynamicParameters( );
                param.Add("@Questions", General.ConvertToDataTable(question).AsTableValuedParameter("QuestionUDTT"));
                param.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                var SavedEntity = connection.QuerySingleOrDefault<Question>("Question_InsertByUDTT"
                    , param, commandType: CommandType.StoredProcedure, commandTimeout: 240);
                var message = param.Get<string>("@Message");
                if ( message?.Contains("OK") == true )
                    return $"{message}";
                return "Failed: " + message;
            }
        }

        public List<Question> GetByDate (DateTime CreatedDate)
        {
            var result = new List<Question>( );

            using ( var connection = DatabaseHelper.GetConnection( ) )
            {
                connection.Open( );

                string sql = @"
                    SELECT 
                        Id,
                        Content,
                        AnswerA,
                        AnswerB,
                        AnswerC,
                        AnswerD,
                        CorrectAnswer,
                        CreatedDate
                    FROM Questions
                    WHERE CreatedDate = @CreatedDate
                    ORDER BY Id ASC;
                ";

                using ( var command = new SqlCommand(sql, connection) )
                {
                    command.Parameters.AddWithValue("@CreatedDate", CreatedDate.Date);

                    using ( var reader = command.ExecuteReader( ) )
                    {
                        while ( reader.Read( ) )
                        {
                            var question = new Question
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Content = reader["Content"].ToString( ),
                                AnswerA = reader["AnswerA"].ToString( ),
                                AnswerB = reader["AnswerB"].ToString( ),
                                AnswerC = reader["AnswerC"].ToString( ),
                                AnswerD = reader["AnswerD"].ToString( ),
                                CorrectAnswer = reader["CorrectAnswer"].ToString( ),
                            };

                            result.Add(question);
                        }
                    }
                }
            }

            return result;
        }

        public List<Question> GetByDate2 (DateTime CreatedDate)
        {
            using ( var connection = DatabaseHelper.GetConnection( ) )
            {
                connection.Open( );
                var param = new DynamicParameters( );
                param.Add("@CreatedDate",CreatedDate);
                var result = connection.Query<Question>("Question_GetByDate",param
                    ,commandType:CommandType.StoredProcedure,commandTimeout:240);

                return result.ToList();
            }
        }
    }
}
