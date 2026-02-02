//------------------working code--------------------------
using Opc.Ua;
using Opc.Ua.Configuration;
using System;

class Program
{
    static void Main()
    {
        var application = new ApplicationInstance
        {
            ApplicationName = "AnonymousOpcUaServer",
            ApplicationType = ApplicationType.Server
        };

        var config = new ApplicationConfiguration
        {
            ApplicationName = "AnonymousOpcUaServer",
            ApplicationUri = "urn:localhost:AnonymousOpcUaServer",
            ApplicationType = ApplicationType.Server,

            SecurityConfiguration = new SecurityConfiguration
            {
                AutoAcceptUntrustedCertificates = true,

                ApplicationCertificate = new CertificateIdentifier
                {
                    StoreType = "Directory",
                    StorePath = "pki/server",
                    SubjectName = "CN=AnonymousOpcUaServer"
                },

                TrustedPeerCertificates = new CertificateTrustList
                {
                    StoreType = "Directory",
                    StorePath = "pki/trusted"
                },

                TrustedIssuerCertificates = new CertificateTrustList
                {
                    StoreType = "Directory",
                    StorePath = "pki/issuer"
                },

                RejectedCertificateStore = new CertificateTrustList
                {
                    StoreType = "Directory",
                    StorePath = "pki/rejected"
                }
            },


            ServerConfiguration = new ServerConfiguration
            {
                BaseAddresses = { "opc.tcp://127.0.0.1:4840" },
                SecurityPolicies =
                {
                    new ServerSecurityPolicy
                    {
                        SecurityMode = MessageSecurityMode.None,
                        SecurityPolicyUri = SecurityPolicies.None
                    }
                },
                UserTokenPolicies =
                {
                    new UserTokenPolicy(UserTokenType.Anonymous)
                }
            },

            TransportQuotas = new TransportQuotas
            {
                OperationTimeout = 15000
            }
        };

        config.Validate(ApplicationType.Server).Wait();
        application.ApplicationConfiguration = config;

        // 5) THIS LINE IS THE MAGIC (auto-creates certificate)
        application.CheckApplicationInstanceCertificatesAsync(false, 2048);

        var server = new AnonymousServer();
        application.Start(server).Wait();

        Console.WriteLine("✅ OPC UA Server running at opc.tcp://127.0.0.1:4840");

        var timer = new System.Timers.Timer(3000);
        timer.Elapsed += (s, e) => server.DemoNodeManager?.Update();
        timer.Start();

        Console.WriteLine("Press ENTER to stop server...");
        Console.ReadLine();
    }
}
