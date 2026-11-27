Batch smallifier

Tool for scanning a Sims 4 mod folder

# AI usage disclosure

I used copilot for a few things

- Filling some gaps in the ReactiveUI and DynamicData libraries' documents. They are... very verbose and seem generated
- Updating solution projects to newer sdk-style projects, and multitarget .net framework and net11:
  - Migrated solution projects from the existing build layout to SDK-style projects and defined shared target-framework properties.
  - Updated resource/settings-generated code and build-time assembly-version generation.

and notably did not use it for

- core architecture design:
  - directory scan, fan-out
  - reactive, updatable 'log' entries that all funnel together and get represented in one flat list
  - usage of parallelism

