// Tests share no mutable static state, so they can run in parallel per method.
[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]
