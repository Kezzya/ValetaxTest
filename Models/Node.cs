using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ValetaxTest.Models;

public class Node
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string TreeName { get; set; } = string.Empty;

    public long? ParentNodeId { get; set; }

    [ForeignKey(nameof(ParentNodeId))]
    public Node? ParentNode { get; set; }

    public ICollection<Node> Children { get; set; } = new List<Node>();
}
