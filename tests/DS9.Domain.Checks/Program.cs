using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var w=new Ward();w.RegisterBed("B01");w.RegisterBed("B02");var stay=Guid.NewGuid();w.Assign("B01",stay);Check(w.Available==1);Reject(()=>w.Assign("B01",Guid.NewGuid()));Reject(()=>w.Assign("B02",stay));Reject(()=>w.Release("B01",Guid.NewGuid()));w.Release("B01",stay);Check(w.Available==2);
Console.WriteLine($"PASS: {passed} domain assertions");
