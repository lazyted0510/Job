using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Job.Models;

public partial class Manager
{
    
    public int ManagerId { get; set; }
    [Display(Name = "管理者姓名")]
    [Required(ErrorMessage = "管理者名稱不可為空")]
    public string? ManagerName { get; set; }
    [Display(Name = "帳號")]
    [Required(ErrorMessage = "帳號不可為空")]
    public string? Account { get; set; }
    [Display(Name = "密碼")]
    [Required(ErrorMessage = "密碼不可為空")]
    public string? Password { get; set; }
  
    [Display(Name = "權限代碼")]
    [Required(ErrorMessage = "權限代碼不可為空")]
    public int? PermissionId { get; set; }
    [Display(Name = "權限名稱")]
    [Required(ErrorMessage = "權限名稱不可為空")]
    public string? PermissionName { get; set; }
}
