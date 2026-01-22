# Install Azure.Storage.Queues if needed
# Install-Package Azure.Storage.Queues -Source nuget.org

Add-Type -Path "C:\Users\anwarulhaq\.nuget\packages\azure.storage.queues\12.17.1\lib\net6.0\Azure.Storage.Queues.dll"
Add-Type -Path "C:\Users\anwarulhaq\.nuget\packages\azure.storage.common\12.16.0\lib\net6.0\Azure.Storage.Common.dll"
Add-Type -Path "C:\Users\anwarulhaq\.nuget\packages\azure.core\1.35.0\lib\net6.0\Azure.Core.dll"

$connectionString = "UseDevelopmentStorage=true"
$queueName = "queue-1"

$queueClient = [Azure.Storage.Queues.QueueClient]::new($connectionString, $queueName)

Write-Host "Fetching messages from queue: $queueName"
$messages = $queueClient.ReceiveMessages(32)

foreach ($message in $messages.Value) {
    Write-Host "`nMessage ID: $($message.MessageId)"
    Write-Host "Inserted: $($message.InsertedOn)"
    Write-Host "Content:"
    Write-Host $message.MessageText
    Write-Host "---"
}
