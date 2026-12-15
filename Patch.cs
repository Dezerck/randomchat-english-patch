using System;
using System.IO;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

class RandomChatEnglish {
    class Block {
        public string FileName, Hash;
        public int OldSize, NewSize;
        public Block(string file, int oldSize, int newSize, string hash) {
            FileName = file; OldSize = oldSize; NewSize = newSize; Hash = hash;
        }
    }
    class Item {
        public string Name, Original, English;
        public Block[] Blocks;
        public Item(string name, string oldHash, string newHash, params Block[] blocks) {
            Name = name; Original = oldHash; English = newHash; Blocks = blocks;
        }
    }
    static readonly Item[] Items = {
        new Item(@"resources.assets","7c20ef5fc8cd34083b0d50665e77b78b576a50fb388419efe75a071099ef4afb","ddbf1b9ba6665812decd42355a030346df5f2e12cf062bb48326bd95fdf90d58",
            new Block("0.delta",18203816,18024744,"0d448ae1180cb34cc9e3269a9c43f80a340ced7b0c9dbcfc3940f118e0d5f206")),
        new Item(@"level0","333752a9a90954d7a29452e22610debf095deea08f6ff87712bef181ba114ad8","e355c1e5ccc933744aaf1fbc31519a4da7a9bbaedc41bb44e4efda1d587c7018",
            new Block("1.delta",7995768,7991808,"e8cde1c2bab5cd7ce1026b9e0af67f34fe3e8218b0bdb3d7a4687c078dfc7346")),
        new Item(@"sharedassets0.assets","943ad089184ca5f4cc11fcf87c8d457ded55b9455026ca3b32847add94b10523","60ec6ffd57cba77de3608eaca92f256e37f10459cd12f12f9a101d658a470fc6",
            new Block("2.0.delta",16879648,16879520,"752e475bd4aa1004893131b5266845e35789d9c6e3a3e0cfbf1af12a96c40469"),
            new Block("2.1.delta",16879648,16879520,"edea842de7443865d2cabd89cad7fa7d4f0083942267a0c809df5a8a32670059"),
            new Block("2.2.delta",16879648,16879520,"41319a848a5d9aad8373019b0533d53b58890b2210e9403cd72b926902ad7fd6"),
            new Block("2.3.delta",16879648,16879520,"6777ac5f40743bf4bc66ee9c2436c9fa884a7791a6985775e91abfd3c4c57885"),
            new Block("2.4.delta",16879648,16879520,"990f145209acc0c1cc3590b40034aef8756b94be12124ee5d1c3bf1c8b41e18e"),
            new Block("2.5.delta",16879648,16879520,"316f579cb53932ff75720d7e21a01b877b1f1ddfb071ae21e806ce99ff9a5333")),
        new Item(@"Managed\Assembly-CSharp-firstpass.dll","b44ef595a62d0ba595106e77fee20b1921613e3d10b3d43f7cd2aef8401ba477","9eb127b42c0fd391d8f82f7441422a1e4c811ef0295bb79edf1280a4755f3aa8",
            new Block("3.delta",2845696,2828800,"4f48220e5bb5e11eaf5e66b0e7b9198a9150f8e03bf7c5079a1e791eb8af3db6"))
    };
    static readonly string Home = AppDomain.CurrentDomain.BaseDirectory;
    static readonly string Data = Path.GetFullPath(Path.Combine(Home, @"..\RandomChat_Data"));
    static readonly string Backup = Path.Combine(Data, "RandomChat-English-backup-20314981");
    static string Live(Item i) { return Path.Combine(Data, i.Name); }
    static string Stock(Item i) { return Path.Combine(Backup, Path.GetFileName(i.Name)); }

    [StructLayout(LayoutKind.Sequential)]
    struct BufferIn {
        public IntPtr Pointer; public UIntPtr Size; public int Editable;
        public BufferIn(IntPtr ptr, int size) { Pointer=ptr; Size=(UIntPtr)(uint)size; Editable=0; }
    }
    [StructLayout(LayoutKind.Sequential)]
    struct BufferOut { public IntPtr Pointer; public UIntPtr Size; }

    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport("msdelta.dll", SetLastError=true)]
    static extern bool ApplyDeltaB(long flags, BufferIn source, BufferIn delta, out BufferOut result);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport("msdelta.dll")]
    static extern bool DeltaFree(IntPtr data);

    static string Hash(Stream s) {
        using (var alg = SHA256.Create())
            return BitConverter.ToString(alg.ComputeHash(s)).Replace("-","").ToLowerInvariant();
    }
    static void Verify(string path,string expected) {
        using (var stream = File.OpenRead(path))
            if (Hash(stream) != expected)
                throw new IOException("File does not match this version: " + path);
    }
    static void Build(Item i, string dest) {
        using (var input = new BinaryReader(File.OpenRead(Stock(i))))
        using (var output = new FileStream(dest, FileMode.CreateNew, FileAccess.Write)) {
            foreach (var b in i.Blocks) {
                byte[] src = input.ReadBytes(b.OldSize);
                byte[] patch = File.ReadAllBytes(Path.Combine(Home,b.FileName));
                if (src.Length != b.OldSize || Hash(new MemoryStream(patch)) != b.Hash)
                    throw new IOException("Invalid patch or source for " + b.FileName);
                var h1=GCHandle.Alloc(src,GCHandleType.Pinned);
                var h2=GCHandle.Alloc(patch,GCHandleType.Pinned);
                try {
                    BufferOut result;
                    if (!ApplyDeltaB(0,new BufferIn(h1.AddrOfPinnedObject(),src.Length),
                        new BufferIn(h2.AddrOfPinnedObject(),patch.Length),out result))
                        throw new Win32Exception(Marshal.GetLastWin32Error());
                    try {
                        if (result.Size.ToUInt64() != (ulong)b.NewSize) throw new IOException("Unexpected output size");
                        var bytes=new byte[b.NewSize];
                        Marshal.Copy(result.Pointer,bytes,0,bytes.Length);
                        output.Write(bytes,0,bytes.Length);
                    } finally { DeltaFree(result.Pointer); }
                } finally { h2.Free(); h1.Free(); }
            }
        }
    }
    static void Run(bool restore) {
        if (!Directory.Exists(Data) || !File.Exists(Path.Combine(Data,@"..\RandomChat.exe")))
            throw new IOException("Put this extracted patch folder directly beside RandomChat.exe.");
        if (System.Diagnostics.Process.GetProcessesByName("RandomChat").Length != 0)
            throw new IOException("Close Random Chat first.");
        string attempt=Path.Combine(Data,"RandomChat-English-stage-"+Guid.NewGuid().ToString("N"));
        string[] next=new string[Items.Length], prev=new string[Items.Length];
        foreach (var i in Items) {
            using (var s=File.Open(Live(i),FileMode.Open,FileAccess.Read,FileShare.None)) {
                string hash=Hash(s);
                if (hash != (restore ? i.English : i.Original))
                    throw new IOException("Unexpected version of "+i.Name+". Check build, mods and installed language. No files replaced.");
            }
            if (restore || File.Exists(Stock(i))) Verify(Stock(i),i.Original);
            if (!restore) foreach (var b in i.Blocks) Verify(Path.Combine(Home,b.FileName),b.Hash);
        }
        Directory.CreateDirectory(Backup);
        Directory.CreateDirectory(attempt);
        int done=0;
        try {
            for(int k=0;k<Items.Length;k++) {
                Item i=Items[k];
                Console.WriteLine("Preparing "+i.Name);
                next[k]=Path.Combine(attempt,"new"+k);
                prev[k]=Path.Combine(attempt,"old"+k);
                if(!restore && !File.Exists(Stock(i))) File.Copy(Live(i),Stock(i));
                Verify(Stock(i),i.Original);
                if(restore) File.Copy(Stock(i),next[k]); else Build(i,next[k]);
                Verify(next[k],restore ? i.Original : i.English);
            }
            for(int k=0;k<Items.Length;k++) {
                Item i=Items[k];
                Verify(Live(i),restore ? i.English : i.Original);
                File.Replace(next[k],Live(i),prev[k]);
                done++;
                Verify(Live(i),restore ? i.Original : i.English);
            }
        } catch {
            for(int k=done-1;k>=0;k--) {
                try { File.Replace(prev[k],Live(Items[k]),null); }
                catch(Exception e) { Console.WriteLine("Recovery needed. Keep "+attempt+" and "+Backup+". "+e.Message); }
            }
            throw;
        } finally {
            try {
                foreach(var path in next) if(File.Exists(path)) File.Delete(path);
                if(done==Items.Length) {
                    foreach(var i in Items) Verify(Live(i),restore ? i.Original : i.English);
                    foreach(var path in prev) if(File.Exists(path)) File.Delete(path);
                }
                if(Directory.GetFileSystemEntries(attempt).Length==0) Directory.Delete(attempt);
            } catch(Exception e) { Console.WriteLine("Temporary files retained. "+e.Message); }
        }
        Console.WriteLine(restore ? "Original files restored and verified." : "English installed and verified.");
        Console.WriteLine("Original backup retained in "+Backup);
    }
    static int Main() {
        Console.WriteLine("Random Chat | Unofficial English MTL | v0.1.0 beta | Steam 20314981");
        Console.WriteLine("Game data: "+Data);
        Console.WriteLine("Close the game. Type I to install, U to restore, or press Enter to cancel.");
        string op=(Console.ReadLine()??"").Trim().ToUpperInvariant();
        if(op!="I" && op!="U") return 0;
        int code=0;
        try { Run(op=="U"); }
        catch(Exception e) { Console.Error.WriteLine("Stopped. "+e.Message); code=1; }
        if(!Console.IsInputRedirected) { Console.WriteLine("Press Enter to close."); Console.ReadLine(); }
        return code;
    }
}
