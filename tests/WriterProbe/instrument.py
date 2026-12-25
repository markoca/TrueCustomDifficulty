"""Copy the app sources to tools/writer_probe/obj/src and instrument PatchDocument/PatchNode
so every overwrite, replacement, removal-over-edits and dropped root is logged with the writer
method that caused it. Used by run.sh."""
import re,sys,shutil,os
HERE=os.path.dirname(os.path.abspath(__file__))
SRC=os.path.join(HERE,'..','..','src','TrueCustomDifficulty')
DST=os.path.join(HERE,'obj','src')
if os.path.exists(DST): shutil.rmtree(DST)
shutil.copytree(SRC,DST,ignore=shutil.ignore_patterns('obj','bin'))
p=DST+'/Services/CfgPatchWriterService.cs'
s=open(p,encoding='utf-8').read().replace('\r\n','\n')
def rep(a,b):
    global s
    assert s.count(a)==1,a; s=s.replace(a,b)
# probe class
rep('''    private sealed class PatchDocument
    {''','''    public static class Probe
    {
        public static readonly List<string> Events = new();
        public static string CurrentFile = "";
        public static string Writer()
        {
            var st = new System.Diagnostics.StackTrace();
            foreach (var f in st.GetFrames())
            {
                var m = f.GetMethod();
                if (m is null || m.DeclaringType is null) continue;
                var t = m.DeclaringType.FullName ?? "";
                if (!t.StartsWith("TrueCustomDifficulty.Services.CfgPatchWriterService")) continue;
                var n = m.Name;
                if (n.Contains('<')) { var i = n.IndexOf('<'); var j = n.IndexOf('>'); n = n.Substring(i + 1, j - i - 1); }
                if (n is "Write" || n.StartsWith("AddAssignment") || n.StartsWith("GetOrAdd") || n.StartsWith("SetAssignment")
                    || n.StartsWith("AddReplacement") || n.StartsWith("AddRemoval") || n.StartsWith("RemoveChild")
                    || n.StartsWith("SetRemoval") || n.StartsWith("Clear") || n.StartsWith("SetReference") || n is "Writer" || n is "Hit" || n is ".ctor" || n is "GetDocument" || n.StartsWith("CopyEditsInto"))
                    continue;
                return n;
            }
            return "Write(main loop)";
        }
        public static void Hit(string kind, string where, string detail) => Events.Add(kind + "\\t" + Writer() + "\\t" + where + "\\t" + detail);
    }

    private sealed class PatchDocument
    {
        public string FileTag = "";''')
# root creation paths
s=s.replace('node = new PatchNode(prototype, useBpatch: false, refUrl, refKey);','node = new PatchNode(prototype, useBpatch: false, refUrl, refKey) { FullPath = FileTag + "|" + prototype };')
s=s.replace('var root = new PatchNode(prototype, useBpatch: false);\n            _roots.Add(prototype, root);','var root = new PatchNode(prototype, useBpatch: false) { FullPath = FileTag + "|" + prototype };\n            _roots.Add(prototype, root);')
s=s.replace('node = new PatchNode(name, useBpatch: true);\n                _roots[name] = node;','node = new PatchNode(name, useBpatch: true) { FullPath = FileTag + "|" + name };\n                _roots[name] = node;')
rep('''            else
            {
                node.SetReference(refUrl, refKey);
            }''','''            else
            {
                if (node.ReferenceUrl != refUrl || node.ReferenceKey != refKey)
                    Probe.Hit("REREF", node.FullPath, $"{node.ReferenceUrl};{node.ReferenceKey} -> {refUrl};{refKey} (bpatch={node.UseBpatch})");
                node.SetReference(refUrl, refKey);
            }''')
rep('''        public bool RemoveBpatchRoot(string prototype)
            => _roots.TryGetValue(prototype, out var node) && node.UseBpatch
               && !node.IsRemoval && _roots.Remove(prototype);''','''        public bool RemoveBpatchRoot(string prototype)
        {
            var r = _roots.TryGetValue(prototype, out var node) && node.UseBpatch
               && !node.IsRemoval && _roots.Remove(prototype);
            if (r) Probe.Hit("DROP_ROOT", FileTag + "|" + prototype, "created by " + node!.CreatedBy + "; keys=" + node.Summary());
            return r;
        }''')
# PatchNode
rep('''        public bool IsRemoval { get; private set; }
''','''        public bool IsRemoval { get; private set; }
        public string FullPath = "";
        public string CreatedBy = Probe.Writer();
        public string Summary() => string.Join(",", _assignments.Keys.Concat(_children.Keys).Take(6));
        private readonly Dictionary<string, string> _setBy = new(StringComparer.Ordinal);
        private bool HasContent => _assignments.Count > 0 || _children.Count > 0;
''')
rep('''        public void SetRemoval()
        {
            IsRemoval = true;''','''        public void SetRemoval()
        {
            if (!IsRemoval && HasContent)
                Probe.Hit("REMOVAL_OVER_EDITS", FullPath, string.Join(",", _assignments.Keys.Concat(_children.Keys)));
            IsRemoval = true;''')
rep('''            if (!_children.TryGetValue(name, out var node))
            {
                node = new PatchNode(name, useBpatch);
                _children[name] = node;
            }
            else if (!useBpatch)
            {
                node.UseBpatch = false;
            }
            return node;''','''            if (!_children.TryGetValue(name, out var node))
            {
                node = new PatchNode(name, useBpatch) { FullPath = FullPath + "/" + name };
                if (_assignments.ContainsKey(name))
                    Probe.Hit("SHAPE", node.FullPath, "child created where assignment exists");
                _children[name] = node;
            }
            else if (!useBpatch)
            {
                if (node.UseBpatch && node.HasContent)
                    Probe.Hit("BPATCH_TO_PLAIN", node.FullPath, "existing bpatch node with edits becomes full replacement");
                node.UseBpatch = false;
            }
            if (IsRemoval)
                Probe.Hit("EDIT_UNDER_REMOVAL", node.FullPath, "child added under removenode");
            return node;''')
rep('''        public void SetAssignment(string key, string value)
        {
            _children.Remove(key);
            _assignments[key] = value;
        }''','''        public void SetAssignment(string key, string value)
        {
            if (_children.Remove(key))
                Probe.Hit("SHAPE", FullPath + "/" + key, "assignment replaced a child struct");
            var w = Probe.Writer();
            if (_assignments.TryGetValue(key, out var old) && _setBy.TryGetValue(key, out var oldW) && oldW != w)
                Probe.Hit(old == value ? "SAME_VALUE" : "OVERWRITE", FullPath + "/" + key, $"{oldW}={old} -> {w}={value}");
            if (IsRemoval)
                Probe.Hit("EDIT_UNDER_REMOVAL", FullPath + "/" + key, value);
            _assignments[key] = value;
            _setBy[key] = w;
        }''')
rep('''        public void RemoveAssignment(string key) => _assignments.Remove(key);''','''        public void RemoveAssignment(string key)
        {
            if (_assignments.Remove(key))
                Probe.Hit("UNSET", FullPath + "/" + key, "assignment removed");
        }''')
rep('''        public void RemoveChild(string name) => _children.Remove(name);''','''        public void RemoveChild(string name)
        {
            if (_children.TryGetValue(name, out var c) && c.HasContent)
                Probe.Hit("REPLACED", c.FullPath, "existing child with edits replaced/removed");
            _children.Remove(name);
        }''')
rep('''        public void Clear()
        {''','''        public void Clear()
        {
            if (HasContent) Probe.Hit("CLEARED", FullPath, string.Join(",", _assignments.Keys.Concat(_children.Keys)));''')
open(p,'w',encoding='utf-8').write(s)
# document file tag: find GetDocument
s=open(p,encoding='utf-8').read()
m=re.search(r'private static PatchDocument GetDocument\(IDictionary<string, PatchDocument> documents, string file\)\n\s*\{(.*?)\n    \}',s,re.S)
print(m.group(0)[:600])
s=open(p,encoding='utf-8').read()
n=s.count('new PatchDocument()')
s=s.replace('document = new PatchDocument();\n            documents[file] = document;','document = new PatchDocument { FileTag = file };\n            documents[file] = document;')
open(p,'w',encoding='utf-8').write(s)
print('new PatchDocument() occurrences', n)

# Keep the probe's embedded resources in step with the app csproj.
app = open(os.path.join(SRC, 'TrueCustomDifficulty.csproj'), encoding='utf-8').read()
items = re.findall(r'<EmbeddedResource Include="([^"]*)" LogicalName="([^"]*)"', app)
probe_path = os.path.join(HERE, 'WriterProbe.csproj')
probe = open(probe_path, encoding='utf-8').read()
probe = re.sub(r'\s*<EmbeddedResource Include="[^"]*" LogicalName="[^"]*" />', '', probe)
block = ''.join(f'\n    <EmbeddedResource Include="obj/src/{i.replace(chr(92), "/")}" LogicalName="{l}" />' for i, l in items)
probe = probe.replace('<Compile Include="Shims.cs" />', '<Compile Include="Shims.cs" />' + block, 1)
open(probe_path, 'w', encoding='utf-8').write(probe)
