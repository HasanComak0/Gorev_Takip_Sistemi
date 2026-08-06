using System.ComponentModel.DataAnnotations;

namespace Gorev_Takip_Sistemi.Models;

public class TodoItem
{
    public int Id { get; set; }
    [Required(ErrorMessage ="Görev Başlığı Boş Bırakılamaz")]
    public string Title { get; set; }
    public bool IsCompleted { get; set; }
}
