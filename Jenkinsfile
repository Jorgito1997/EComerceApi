pipeline {
  agent any
  stages {
     stage('Entrando al directorio principal') {
      steps {
        sh 'cd Presentation.WebApi/'
      }
    }
    stage('Restaurando Dependencias') {
      steps {
        sh 'dotnet restore'
      }
    }
    
    stage('Publicar') {
      steps {
        sh 'dotnet publish -c Release'
      }
     }

     stage('Mover') {
      steps {
        sh 'rm -rf publish/'
        sh 'mv Presentation.WebApi/bin/Release/net6.0/publish/ publish/'
      }
     }
  
    stage('Deploy for develop') {
	  when{
          branch 'develop'
      }
      steps {
        sshPublisher(publishers: [
                                   sshPublisherDesc(
                                           configName: 'WineJaunt Dev',
                                           transfers: [
                                                   sshTransfer(excludes: '',
                                                   execTimeout: 120000,
                                                   flatten: false,
                                                   makeEmptyDirs: false,
                                                   noDefaultExcludes: false,
                                                   patternSeparator: '[, ]+',
                                                   remoteDirectory: '/tradingtester_devbackend/',
                                                   remoteDirectorySDF: false,
                                                   removePrefix: '',
                                                   execCommand: 'pm2 restart "TradingTester_DEV_API"',
                                                    sourceFiles: 'publish/**/*')
                                                   ],
                                                   usePromotionTimestamp: false,
                                                   useWorkspaceInPromotion: false,
                                                   verbose: true
                                               )
                                       ])
      }
    }
	
	stage('Deploy for production') {
	  when{
          branch 'master'
      }
      steps {
		sshPublisher(publishers: [
                                   sshPublisherDesc(
                                           configName: 'WineJaunt Dev',
                                           transfers: [
                                                   sshTransfer(excludes: '',
                                                   execTimeout: 120000,
                                                   flatten: false,
                                                   makeEmptyDirs: false,
                                                   noDefaultExcludes: false,
                                                   patternSeparator: '[, ]+',
                                                   remoteDirectory: '/tradingtester_backend/',
                                                   remoteDirectorySDF: false,
                                                   removePrefix: '',
                                                   execCommand: 'pm2 restart "TradingTester_API"',
                                                    sourceFiles: 'publish/**/*')
                                                   ],
                                                   usePromotionTimestamp: false,
                                                   useWorkspaceInPromotion: false,
                                                   verbose: true
                                               )
                                       ])
      }
    }
  }
}