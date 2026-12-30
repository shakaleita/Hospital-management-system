namespace DS9.Domain;
public sealed class Ward {
 private readonly Dictionary<string,Guid?> beds=new(StringComparer.OrdinalIgnoreCase);
 public void RegisterBed(string bed){ArgumentException.ThrowIfNullOrWhiteSpace(bed); if(!beds.TryAdd(bed.Trim(),null))throw new InvalidOperationException("Duplicate bed");}
 public void Assign(string bed,Guid stay){
  if(stay==Guid.Empty)throw new ArgumentException("Stay required");
  if(!beds.TryGetValue(bed,out var occupant)||occupant.HasValue||beds.ContainsValue(stay))throw new InvalidOperationException("Bed or stay unavailable");
  beds[bed]=stay;
 }
 public void Release(string bed,Guid stay){if(stay==Guid.Empty||!beds.TryGetValue(bed,out var occupant)||occupant!=stay)throw new InvalidOperationException("Assignment mismatch");beds[bed]=null;}
 public int Available=>beds.Values.Count(x=>!x.HasValue);
}
