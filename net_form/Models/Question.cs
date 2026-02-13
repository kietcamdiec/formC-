using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace net_form.Models;

[Table("questions")]
public partial class Question
{
	[Key]
	[Column("id")]
	public long Id { get; set; }

	[Column("bank_id")]
	[Required]
	public long BankId { get; set; }

	[Column("type_id")]
	[Required]
	public int TypeId { get; set; }

	[Column("question_text")]
	[Required(ErrorMessage = "Please enter question text")]
	public string QuestionText { get; set; } = string.Empty;

	[Column("points", TypeName = "decimal(5, 2)")]
	public decimal? Points { get; set; } = 1;

	[Column("status")]
	[StringLength(20)]
	[Unicode(false)]
	public string? Status { get; set; } = "inactive";

	[Column("created_at", TypeName = "datetime")]
	public DateTime? CreatedAt { get; set; } = DateTime.Now;

	// 🔥 IMPORTANT: Navigation properties MUST NOT be validated
	[ValidateNever]
	[ForeignKey("BankId")]
	[InverseProperty("Questions")]
	public virtual QuestionBank? Bank { get; set; }

	[ValidateNever]
	[ForeignKey("TypeId")]
	[InverseProperty("Questions")]
	public virtual QuestionType? Type { get; set; }

	[ValidateNever]
	[InverseProperty("Question")]
	public virtual QuestionEssayConfig? QuestionEssayConfig { get; set; }

	[ValidateNever]
	[InverseProperty("Question")]
	public virtual QuestionFeedback? QuestionFeedback { get; set; }

	[ValidateNever]
	[InverseProperty("Question")]
	public virtual ICollection<QuestionMatch> QuestionMatches { get; set; } = new List<QuestionMatch>();

	[ValidateNever]
	[InverseProperty("Question")]
	public virtual ICollection<QuestionOption> QuestionOptions { get; set; } = new List<QuestionOption>();
}
