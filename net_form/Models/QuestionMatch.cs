using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace net_form.Models;

[Table("question_matches")]
public partial class QuestionMatch
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("question_id")]
    public long QuestionId { get; set; }

    [Column("left_text")]
    [StringLength(255)]
    public string LeftText { get; set; } = null!;

    [Column("right_text")]
    [StringLength(255)]
    public string RightText { get; set; } = null!;

    [ForeignKey("QuestionId")]
    [InverseProperty("QuestionMatches")]
    public virtual Question Question { get; set; } = null!;
}
