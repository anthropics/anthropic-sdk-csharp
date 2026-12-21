fix(meai): keep the container ID when skill tools are added through the beta IChatClient

When `ChatOptions.Tools` held a skill from `BetaSkillParams.AsAITool()`, the container set through `ChatOptions.RawRepresentationFactory` was replaced, so its ID and other fields were dropped and the request did not reuse that container. The container is now sent whole, with those skills added after its own.
An expired container ID, which used to be ignored, can now fail the call.
So can an invalid container ID, or a container field that is malformed or unknown to the API.
