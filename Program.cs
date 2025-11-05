
//Bir executable project ve bir CustomValidator Library  yaradirsiz.

//1.Executable proyektinde Person clasi yaradirsiz{
//username, password, name, surname, age, Birthday
//} propertileri olacaq.
//2.Custom validator Library daxilinde Validator Clasi yaradirsiz ve bu clasin icinde validatorlarinizi yazirsiz.
//2.1.UserName Validator(minimum 2 simvol olmalidir)
//2.2.Name, Surname Validator(minimum 2 simvol olmalidir)
//2.3.Password(minimum 8 simvol olmalidir, daxilinde reqem, simvol, boyuk herf kicik herf olmalidir )
//2.4.Age validator (0 dan boyuk olmalidir)
//2.5.BirthDay validator(ili 1970 ci ilden kicik ola bilmez)

//3.CustomValidator kitabxanasini Exetuable Proyekte elave edirsiz.
//3.Her defe yeni Person yaradanda onun melumatlarini bu validatorlar ile yoxlayib daha sonra  elave edirsiz

using ExecutableProject.Models;
using CustomValidator;

Person person = new(new Validator("T", "5535363636331", "S", "h", 0, new DateTime(1970, 5, 9)));
