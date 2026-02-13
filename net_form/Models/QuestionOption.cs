using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace net_form.Models;

[Table("question_options")]
public partial class QuestionOption
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("question_id")]
    public long QuestionId { get; set; }

    [Column("option_text")]
    public string OptionText { get; set; } = null!;

    [Column("is_correct")]
    public bool? IsCorrect { get; set; }

    [Column("blank_key")]
    [StringLength(50)]
    [Unicode(false)]
    public string? BlankKey { get; set; }

    [ForeignKey("QuestionId")]
    [InverseProperty("QuestionOptions")]
    public virtual Question Question { get; set; } = null!;
}
