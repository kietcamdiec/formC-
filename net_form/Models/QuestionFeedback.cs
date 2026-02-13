using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace net_form.Models;

[Table("question_feedback")]
public partial class QuestionFeedback
{
    [Key]
    [Column("question_id")]
    public long QuestionId { get; set; }

    [Column("correct_feedback")]
    public string? CorrectFeedback { get; set; }

    [Column("incorrect_feedback")]
    public string? IncorrectFeedback { get; set; }

    [ForeignKey("QuestionId")]
    [InverseProperty("QuestionFeedback")]
    public virtual Question Question { get; set; } = null!;
}
