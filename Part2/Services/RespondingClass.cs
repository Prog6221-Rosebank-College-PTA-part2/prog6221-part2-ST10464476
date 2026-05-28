using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Part2.Services;


	public delegate string ResponseDelegate(string message);
	public class RespondingClass{
		private string currentTopic = null;
        private Dictionary<string, List<string>> topicDetails = new Dictionary<string, List<string>>();
		public string Responding(string message){
			string msg = message;
			if (message.Contains("tell me more", StringComparison.OrdinalIgnoreCase)|| message.Contains("give more",StringComparison.OrdinalIgnoreCase))
    {
        if (!string.IsNullOrEmpty(currentTopic))
        {
            return GetDetailedResponse(currentTopic);
        }
        else
        {
            return "You haven't asked about any security topics yet. What would you like to know about?";
        }
    }
	string detectedTopic = StoreTopic(message);
            if (!string.IsNullOrEmpty(detectedTopic))
            {
                currentTopic = detectedTopic;
            }
            		
			Dictionary<string, string> response = new Dictionary<string, string>()
			{
			
			    { "hello", "Hi there! How can I help you today?" },
                { "hi", "Hello! Welcome to our support service." },
                { "hey", "Hey! How are you doing?" },
                { "help", "I'm here to assist you. What do you need help with?" },
                {"What can i ask?","You can ask me about passwords, phishing scam, Cyber crimes,  encyptions, vpn, sercurity, ,or how to stay safe in the internet!"},
                {"phishing","Phishing is a cyber crime where attackers trick people into giving personal information through fake emails, messages, or websites. Always check links carefully and never share passwords online."},
                {"cyber crime","Cyber crime includes illegal activities like hacking, scams, identity theft, and spreading malware. Stay safe by using strong passwords, updating software, and avoiding suspicious links."},
                {"how to stay safe in the internet","Stay safe online by using strong passwords, avoiding suspicious links, and protecting your personal information."},
				{"password","a secret word or phrase that must be used to gain admission to a place:"},{"2fa","2FA stands for Two-Factor Authentication"},
                {"vpn", "VPN (Virtual Private Network) is a tool that creates a secure, encrypted tunnel for your internet traffic. It hides your real IP address and physical location,"},
                {"malware","malicious software,” is an umbrella term that describes any malicious program or code that is harmful to systems"},
		        };
			
				foreach (var keyword in response.Keys)
                   {
                if (msg.Contains(keyword))
                {
                    return response[keyword];
                }
			}
					return "I'm not sure how to respond to that. Could you please rephrase or ask something else?";
		  
		}
		public string StoreTopic(string message){
			 string[] keywords = { "password", "security", "phishing","vpn", "cyber crime","how to stay safe on the internet"
             ,"malware","2fa" };
			
			foreach(string keyword in keywords){
				if(message.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                 {
            
                   currentTopic = keyword;
            return keyword; 
        }
	}
			return null;
		}
	
	
	private string GetDetailedResponse(string keyword)
{
    switch (keyword.ToLower())
    {
        case "password":
            return "Passwords should be long, unique, and difficult to guess. " +
                   "Use a combination of uppercase letters, lowercase letters, numbers, and symbols. " +
                   "Avoid using personal information like birthdays or names. " +
                   "A password manager can help store passwords securely, and enabling two-factor authentication adds extra protection.";

        case "security":
            return "Cyber security is the practice of protecting devices, networks, and personal information from cyber threats. " +
                   "You can improve your security by keeping software updated, using antivirus programs, avoiding suspicious downloads, and creating strong passwords.";

        case "phishing":
            return "Phishing is a scam where attackers pretend to be trusted companies or people to steal sensitive information. " +
                   "These attacks often happen through fake emails, text messages, or websites. " +
                   "Never click suspicious links, download unknown attachments, or share passwords online without verifying the source.";

        case "cyber crime":
            return "Cyber crime refers to illegal activities carried out using computers or the internet. " +
                   "Examples include hacking, identity theft, online scams, spreading malware, and stealing personal information. " +
                   "To stay safe, use secure passwords, avoid suspicious websites, and keep your devices updated.";

        case "how to stay safe on the internet":
            return "Internet safety means protecting yourself online from scams, hackers, and harmful content. " +
                   "Always use strong passwords, avoid sharing personal information publicly, and be careful when using public Wi-Fi networks. " +
                   "Think carefully before clicking on links or downloading files.";

        case "malware":
            return "Malware is harmful software designed to damage devices or steal information. " +
                   "Common types include viruses, worms, ransomware, and spyware. " +
                   "Protect your computer by installing antivirus software and avoiding untrusted downloads.";

        case "vpn":
            return "A VPN, or Virtual Private Network, helps protect your online privacy by encrypting your internet connection. " +
                   "It is useful when using public Wi-Fi because it helps prevent hackers from intercepting your data.";

        case "2fa":
            return "Two-factor authentication (2FA) adds an extra layer of security to your accounts. " +
                   "After entering your password, you must verify your identity using a code sent to your phone or email.";

        default:
            return "I can provide information about passwords, phishing, cyber crime, malware, internet safety, VPNs, and online security tips.";
    }
}
}
