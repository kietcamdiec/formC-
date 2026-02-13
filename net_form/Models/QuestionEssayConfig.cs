using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace net_form.Models;

[Table("question_essay_config")]
public partial class QuestionEssayConfig
{
    [Key]
    [Column("question_id")]
    public long QuestionId { get; set; }

    [Column("allow_file_upload")]
    public bool? AllowFileUpload { get; set; }

    [Column("max_words")]
    public int? MaxWords { get; set; }

    [ForeignKey("QuestionId")]
    [InverseProperty("QuestionEssayConfig")]
    public virtual Question Question { get; set; } = null!;
}
